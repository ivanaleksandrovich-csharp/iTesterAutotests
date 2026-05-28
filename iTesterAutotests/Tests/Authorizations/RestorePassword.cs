using FluentAssertions;
using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.TestHelpers.TestRequestFactory;
using Newtonsoft.Json.Linq;
using System.Net;

namespace iTesterAutotests.Tests.Authorizations
{
    [Collection("API")]
    public class RestorePassword
    {
        private readonly ApiClient _client;

        public RestorePassword(ApiFixture fixture)
        {
            _client = fixture.Client;
        }

        //
        // Сброс пароля (reg -> auth -> restore -> auth(old pass) -> auth(default pass))
        //

        [Fact]
        public async Task RestorePassword_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            var authRequest = await RegistrationAndAuthorization();

            var restoreRequest = new AuthorizationClientRestorePasswordRequest()
            {
                Login = authRequest.Login
            };

            // Act
            var restorePasswordResponse = await _client.PatchAsync("/api/authorization/restore", restoreRequest);
            var defaultPassword = await restorePasswordResponse.Content.ReadAsStringAsync();

            var secondAuthResponse = await _client.PostAsync("/api/authorization/token", authRequest);
            authRequest.Password = defaultPassword;

            var thirdAuthResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var restorePasswordResponseBody = await restorePasswordResponse.Content.ReadAsStringAsync();
            restorePasswordResponse.StatusCode.Should().Be(HttpStatusCode.OK, restorePasswordResponseBody);

            var secondAuthResponseBody = await secondAuthResponse.Content.ReadAsStringAsync();
            secondAuthResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, secondAuthResponseBody);

            var thirdAuthResponseBody = await thirdAuthResponse.Content.ReadAsStringAsync();
            thirdAuthResponse.StatusCode.Should().Be(HttpStatusCode.OK, thirdAuthResponseBody);

            var thirdTokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(thirdAuthResponse);
            thirdTokens.Should().NotBeNull();
            thirdTokens!.AccessToken.Should().NotBeNullOrWhiteSpace();
            thirdTokens.RefreshToken.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task RestorePassword_WhenLoginIsMissing_ReturnBadRequest()
        {
            // Arrange
            var restoreRequest = new AuthorizationClientRestorePasswordRequest
            {
                Login = ""
            };

            // Act
            var response = await _client.PatchAsync("/api/authorization/restore", restoreRequest);

            // Assert
            var responseBody = await response.Content.ReadAsStringAsync();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("        ")]
        [InlineData("абвг")]
        [InlineData("abcd")]
        [InlineData("abcd!.fd")]
        [InlineData("12367954")]
        [InlineData("-1236747954")]
        [InlineData(null)]
        [InlineData("OR 1=1")]
        [InlineData("😊😊😊😊😊😊")]
        [InlineData(" ubegrpurueeeeeeeeeeeeeeeeiuerihiruvbuverbrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr")]
        public async Task RestorePassword_WhenLoginIsInvalid_ReturnBadRequest(string? login)
        {
            // Arrange
            var restoreRequest = new AuthorizationClientRestorePasswordRequest
            {
                Login = login
            };

            // Act
            var restoreResponse = await _client.PatchAsync("/api/authorization/restore", restoreRequest);

            // Assert
            var restoreResponseBody = await restoreResponse.Content.ReadAsStringAsync();
            restoreResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, restoreResponseBody);
        }

        private async Task<AuthorizationClientRequest> RegistrationAndAuthorization()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.OK, authResponseBody);

            var tokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(authResponse);
            tokens.Should().NotBeNull();
            tokens!.AccessToken.Should().NotBeNullOrWhiteSpace();

            _client.SetBearerToken(tokens.AccessToken);

            return authRequest;
        }
    }
}