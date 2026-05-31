using FluentAssertions;
using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.Models.Registrations;
using iTesterAutotests.TestHelpers.TestRequestFactory;
using System.Net;

namespace iTesterAutotests.Tests.Authorizations
{
    [Collection("API")]
    public class Logout
    {
        private readonly ApiClient _client;

        public Logout(ApiFixture fixture)
        {
            _client = fixture.Client;
        }

        //
        // Выход из системы (reg -> auth(token 1) -> logout -> auth(token 2))
        //

        [Fact]
        public async Task Logout_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).Build();

            var firstTokens = await RegistrationAndAuthorization(regRequest, authRequest);

            // Act
            var logoutResponse = await _client.DeleteAsync("/api/authorization/logout");
            var secondAuthResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            var secondTokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(secondAuthResponse);

            // Assert
            var logoutResponseBody = await logoutResponse.Content.ReadAsStringAsync();
            logoutResponse.StatusCode.Should().Be(HttpStatusCode.OK, logoutResponseBody);

            var secondAuthResponseBody = await secondAuthResponse.Content.ReadAsStringAsync();
            secondAuthResponse.StatusCode.Should().Be(HttpStatusCode.OK, secondAuthResponseBody);

            secondTokens.Should().NotBeNull();
            secondTokens!.AccessToken.Should().NotBeNullOrWhiteSpace();
            secondTokens.RefreshToken.Should().NotBeNullOrWhiteSpace();

            secondTokens.RefreshToken.Should().NotBe(firstTokens.RefreshToken);
        }

        [Fact] // выход без входа ?
        public async Task Logout_WhenNoToken_ReturnBadRequest()
        {
            // Arrange

            // Act
            var response = await _client.DeleteAsync("/api/authorization/logout");

            // Assert
            var responseBody = await response.Content.ReadAsStringAsync();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        private async Task<AuthorizationClientTokensResponse> RegistrationAndAuthorization(RegistrationClientRequest regRequest, AuthorizationClientRequest authRequest)
        {
            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);

            var tokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(authResponse);

            _client.SetBearerToken(tokens.AccessToken);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.OK, authResponseBody);

            tokens.Should().NotBeNull();
            tokens!.AccessToken.Should().NotBeNullOrWhiteSpace();

            return tokens;
        }
    }
}
