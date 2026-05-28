using System.Text.Json.Serialization;

namespace iTesterAutotests.Models.Authorizations
{
    public class AuthorizationClientTokensResponse
    {
        [JsonPropertyName("accessToken")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("refreshToken")]
        public string RefreshToken { get; set; } = string.Empty;
    }
}