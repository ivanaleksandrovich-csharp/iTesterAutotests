using FluentAssertions;
using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.Models.Registrations;
using iTesterAutotests.TestHelpers.TestRequestFactory;
using System.Net;

namespace iTesterAutotests.Tests.Authorizations
{
    [Collection("API")]
    public class Authorization
    {
        private readonly ApiClient _client;

        public Authorization(ApiFixture fixture)
        {
            _client = fixture.Client;
        }

        //
        // Авторизация (reg -> auth)
        //

        [Fact]
        public async Task Authorization_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            var tokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(authResponse);
            _client.SetBearerToken(tokens.AccessToken);

            // смотрим есть ли пользователь в бд
            var getResponse = await _client.GetAsync("/api/clients");

            var client = await _client.ReadAsAsync<RegistrationClientRequest>(getResponse);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.OK, authResponseBody);

            tokens.Should().NotBeNull();
            tokens.AccessToken.Should().NotBeNullOrWhiteSpace();
            tokens.RefreshToken.Should().NotBeNullOrWhiteSpace();

            getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            client.Login.Should().Be(regRequest.Login);
            client.Email.Should().Be(regRequest.Email);
        }

        [Fact]
        public async Task Authorization_WhenLoginIsEmpty_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).WithoutLogin().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }
        [Fact]
        public async Task Authorization_WhenLoginIsTooLong_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest)
                .WithLogin("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")
                .Build();
            
            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }

        [Fact]
        public async Task Authorization_WhenPasswordIsEmpty_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).WithoutPassword().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }

        [Fact]
        public async Task Authorization_WhenPasswordIsTooLong_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest)
                .WithPassword("1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111")
                .Build();
            
            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }

        [Theory]  
        [InlineData("HwqviuVYU7218!t")]
        [InlineData("AsdHjKlWV123!234da")]
        [InlineData("AsdHjKlWV123!234d")]
        [InlineData("ASDHJKLWV123!234DD")]
        [InlineData("AsdHjKlWV123!234dd ")]
        [InlineData(" AsdHjKlWV123!234dd")]
        [InlineData("asdhjklwv123!234dd")]
        [InlineData(null)]
        [InlineData("𓂀𓂀𓂀𓋹𓁈𓃠𓆃☥𓅓𓆣")]
        public async Task Authorization_WhenPasswordIsIncorrect_ReturnBadRequest(string? password)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).WithPassword(password).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }
    
        [Theory]
        [InlineData("Kate1478")]
        [InlineData(null)]
        [InlineData("Катя1478")]
        [InlineData("𓂀𓂀𓂀𓋹𓁈𓃠𓆃☥𓅓𓆣")]
        [InlineData("autotest_authorization")]
        [InlineData("autotest_authorization_")]
        [InlineData("autotest_authorization_123456")]
        [InlineData("AUTOTEST_AUTHORIZATION")]
        [InlineData("AUTOTEST_AUTHORIZATION_123456")]
        public async Task Authorization_WhenLoginIsIncorrect_ReturnBadRequest(string? login)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).WithLogin(login).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }

        [Theory]  
        [InlineData(" ")]
        [InlineData("          ")]
        [InlineData("                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            ")]
        public async Task Authorization_WhenPasswordIsOnlyWhitespace_ReturnBadRequest(string password)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).WithPassword(password).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }
    
        [Theory]
        [InlineData(" ")]
        [InlineData("          ")]
        [InlineData("                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            ")]
        public async Task Authorization_WhenLoginIsOnlyWhitespace_ReturnBadRequest(string login)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).WithLogin(login).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }

        [Fact]
        public async Task Authorization_WhenAuthorizingWithoutRegistration_ReturnBadRequest()
        {
            // Arrange
            var authRequest = new AuthorizationClientRequestBuilder().Build();

            // Act
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }

        [Theory]
        [InlineData("SELECT * FROM users")]
        [InlineData("DROP DATABASE")]
        [InlineData("OR 1=1")]
        [InlineData("where 1=1")]
        [InlineData("DELETE FROM clients")]
        [InlineData("admin ##")]
        [InlineData("admin --")]
        [InlineData("bash --")]
        public async Task Authorization_WhenLoginInjection_ReturnBadRequest(string login)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).WithLogin(login).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, authResponseBody);
        }
    }
}