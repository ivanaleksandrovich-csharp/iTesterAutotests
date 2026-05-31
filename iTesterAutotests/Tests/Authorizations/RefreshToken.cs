using FluentAssertions;
using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.Models.Registrations;
using iTesterAutotests.TestHelpers.TestRequestFactory;
using System.Net;

namespace iTesterAutotests.Tests.Authorizations
{
    [Collection("API")]
    public class RefreshToken
    {
        private readonly ApiClient _client;

        public RefreshToken(ApiFixture fixture)
        {
            _client = fixture.Client;
        }

        //
        // Смена токена (reg -> auth -> refresh)
        //
        // Рандомные выходные данные с API ?
        //

        [Fact]
        public async Task RefreshToken_WhenRefreshTokenIsValid_ReturnOk()
        {
            // Arrange
            var oldTokens = await RegistrationAndAuthorization();

            var refreshRequest = new AuthorizationClientTokensResponse
            {
                AccessToken = oldTokens.AccessToken,
                RefreshToken = oldTokens.RefreshToken
            };

            // Act
            var authNewTokenResponse = await _client.PostAsync("/api/authorization/refresh", refreshRequest);

            var newTokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(authNewTokenResponse);

            _client.SetBearerToken(newTokens.AccessToken);

            // Assert
            var authNewTokenResponseBody = await authNewTokenResponse.Content.ReadAsStringAsync();
            authNewTokenResponse.StatusCode.Should().Be(HttpStatusCode.OK, authNewTokenResponseBody);

            //newTokens.Should().NotBeNull();
            //newTokens.AccessToken.Should().NotBeNullOrWhiteSpace();
            //newTokens.RefreshToken.Should().NotBeNullOrWhiteSpace();
            //newTokens.AccessToken.Should().NotBe(oldTokens.AccessToken);
        }

        [Theory] // (токен 499 символов)
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("ﮩ⛔ﮩ꧁ᬊᬁᴀﮩദ്ദി ˉ͈̀꒳ˉ͈́ ☕︎)✧٨ـ")]
        [InlineData("1324356")]
        [InlineData("-1241324356")]
        [InlineData("invalid")]
        [InlineData(null)]
        [InlineData("admin ##")]
        [InlineData("6ursaK6UaTMt9ub7bepi3U0tE6/rIhZBBJxMVTKy8Whxdwbi4YY3BX0+bGIwNnP9W39QB9bykB6uLsNrQFRaLWMyYzU1YzYxYTg2YzQ1MzRiMWZkN2Y1MGZkODg1NzRk")]
        [InlineData("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpZCI6IjM4NDE5IiwiZW1haWwiOiJhdXRvdGVzdF82MzkxNTM3NjI1MzQyMjI0ODVAbWFpbC50ZXN0IiwibG9naW4iOiJhdXRvdGVzdF82MzkxNTM3NjI1MzQyMjI0ODUiLCJsYXN0TmFtZSI6Ikl2YW5vdiIsImZpcnN0TmFtZSI6Ikl2YW4iLCJtaWRkbGVOYW1lIjoiSXZhbm92aWNoIiwic2V4IjoiMCIsInBob25lTnVtYmVyIjoiNzk5MTUzNzYyNTYiLCJhZGRyZXNzIjoiTW9zY293Iiwicm9sZSI6IjAiLCJleHAiOjE3ODIzNzE0NTEsImlzcyI6Imh0dHBzOi8vaXRlc3Rlci5vbmxpbmUvIiwiYXVkIjoiaHR0cHM6Ly9pdGVzdGVyLm9ubGluZS8ifQ.ENccMyGqrzsUQSyVB9AOvAjTFsWxDERwEvg6fhpIKZMt")] // 500 символов
        [InlineData("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpZCI6IjM4NDE5IiwiZW1haWwiOiJhdXRvdGVzdF82MzkxNTM3NjI1MzQyMjI0ODVAbWFpbC50ZXN0IiwibG9naW4iOiJhdXRvdGVzdF82MzkxNTM3NjI1MzQyMjI0ODUiLCJsYXN0TmFtZSI6Ikl2YW5vdiIsImZpcnN0TmFtZSI6Ikl2YW4iLCJtaWRkbGVOYW1lIjoiSXZhbm92aWNoIiwic2V4IjoiMCIsInBob25lTnVtYmVyIjoiNzk5MTUzNzYyNTYiLCJhZGRyZXNzIjoiTW9zY293Iiwicm9sZSI6IjAiLCJleHAiOjE3ODIzNzE0NTEsImlzcyI6Imh0dHBzOi8vaXRlc3Rlci5vbmxpbmUvIiwiYXVkIjoiaHR0cHM6Ly9pdGVzdGVyLm9ubGluZS8ifQ.ENccMyGqrzsUQSyVB9AOvAjTFsWxDERwEvg6fhpIKZ")] // 498 символов
        public async Task RefreshToken_WhenRefreshTokenIsInvalid_ReturnBadRequest(string? refreshToken)
        {
            // Arrange
            var oldTokens = await RegistrationAndAuthorization();

            var refreshRequest = new AuthorizationClientTokensResponse
            {
                AccessToken = oldTokens.AccessToken,
                RefreshToken = refreshToken
            };

            // Act
            var refreshResponse = await _client.PostAsync("/api/authorization/refresh", refreshRequest);

            // Assert
            var refreshResponseBody = await refreshResponse.Content.ReadAsStringAsync();
            refreshResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, refreshResponseBody);
        }

        [Fact]
        public async Task RefreshToken_WhenNoTokens_ReturnBadRequest()
        {
            // Arrange
            var refreshRequest = new AuthorizationClientTokensResponse
            {
                AccessToken = "",
                RefreshToken = ""
            };

            // Act
            var response = await _client.PostAsync("/api/authorization/refresh", refreshRequest);

            // Assert
            var responseBody = await response.Content.ReadAsStringAsync();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        [Fact] // отдает разные ошибки (схожая ситуация с первым автотестом)
        public async Task RefreshToken_WhenAgainUsedOldRefreshToken_ReturnBadRequest()
        {
            // Arrange
            var oldTokens = await RegistrationAndAuthorization();

            var refreshRequest = new AuthorizationClientTokensResponse
            {
                AccessToken = oldTokens.AccessToken,
                RefreshToken = oldTokens.RefreshToken
            };

            // Act 
            var firstRefreshResponse = await _client.PostAsync("/api/authorization/refresh", refreshRequest);
            var secondRefreshResponse = await _client.PostAsync("/api/authorization/refresh", refreshRequest);

            // Assert
            var secondRefreshBody = await secondRefreshResponse.Content.ReadAsStringAsync();
            secondRefreshResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, secondRefreshBody);
        }

        private async Task<AuthorizationClientTokensResponse> RegistrationAndAuthorization()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).Build();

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