using FluentAssertions;
using iTesterAutotests.Models.Operations;
using iTesterAutotests.TestHelpers.Api;
using System.Net;

namespace iTesterAutotests.Tests.Operations
{
    [Collection("API")]
    public class Operations : Helper
    {
        public Operations(ApiFixture fixture) : base(fixture)
        {

        }

        [Theory]
        [InlineData("Money?")]
        [InlineData("😊")]
        [InlineData("NewOperation")]
        [InlineData("Account")]
        [InlineData("AccountClose")]
        [InlineData("accountopen")] // 200 Ok ?
        [InlineData("accountOpen")] // 200 Ok ?
        [InlineData("Accountopen")] // 200 Ok ?
        [InlineData("Account Open")]
        [InlineData(" AccountOpen")] // 200 Ok ?
        [InlineData("AccountOpen ")] // 200 Ok ?
        [InlineData("AccountOpen1")]
        [InlineData("ACCOUNTOPEN")] // 200 Ok ?
        [InlineData(" accountrefill ")] // 200 Ok ?
        [InlineData("    accounttransfer")] // 200 Ok ?
        [InlineData("cardorder    ")] // 200 Ok ?
        [InlineData(" ")]
        [InlineData("")]
        [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public async Task Operation_WhenDataIsIncorrect_ReturnBadRequest(string operationCode)
        {
            // Arrange
            await RegistrationAndAuthorization();

            var operationRequest = CreateOperationRequest(operationCode);

            // Act
            var operationResponse = await _client.PutAsync("/api/operations", operationRequest);

            // Assert
            var operationResponseBody = await operationResponse.Content.ReadAsStringAsync();
            operationResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, operationResponseBody);
        }

        //
        // Список операций юзера (reg + auth -> operations)
        //

        [Fact]
        public async Task GetOperations_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            await RegistrationAndAuthorization();

            // Act
            var operationResponse = await _client.GetAsync("/api/operations");

            // Assert
            var operationResponseBody = await operationResponse.Content.ReadAsStringAsync();

            operationResponse.StatusCode.Should().Be(HttpStatusCode.OK, operationResponseBody);

            var operations = await _client.ReadAsAsync<List<OperationResponse>>(operationResponse);

            if (!operations.Any())
                return;

            var operation = operations.First();

            operation.RequestId.Should().BeGreaterThan(0);
            operation.Name.Should().NotBeNullOrWhiteSpace();
            operation.StartDate.Should().NotBe(default);
        }

        //
        // Без auth (operations)
        // в свагере API возвращает 400, но по факту 401
        //

        [Theory]
        [InlineData(AccountOpenOperationCode)]
        [InlineData(AccountRefillOperationCode)]
        [InlineData(AccountTransferOperationCode)]
        [InlineData(CardOrderOperationCode)]
        public async Task Operations_WhenDataIsValid_ReturnBadRequest(string operationCode)
        {
            // Arrange     
            var operationRequest = CreateOperationRequest(operationCode);

            // Act
            var operationResponse = await _client.PutAsync("/api/operations", operationRequest);

            // Assert
            var operationResponseBody = await operationResponse.Content.ReadAsStringAsync();
            operationResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, operationResponseBody);
        }

        //
        // Пополнить счет (reg + auth -> fakeOperation)
        //

        [Theory] // requestId - 5 цифр
        [InlineData("1234")]
        [InlineData("99999")]
        [InlineData("123456")]
        [InlineData("😊")]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        [InlineData("+")]
        [InlineData("SELECT * FROM users")]
        [InlineData("DROP DATABASE")]
        [InlineData("AccountOpen")]
        [InlineData("Перевод")]
        [InlineData("+1234")]
        [InlineData("99999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999")]
        public async Task Operation_WhenRequestIdIsInvalid_ReturnBadRequest(string text)
        {
            await RegistrationAndAuthorization();

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest 
                { 
                    Identifier = "Amount", 
                    Value = "1250" 
                }
            };

            var response = await _client.PatchAsync($"/api/operations?requestId={text}", stepParams);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("88888")]
        [InlineData("234")]
        [InlineData("234567")]
        [InlineData("requestId")]
        [InlineData("русскийязык")]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        [InlineData("-4256534")]
        [InlineData("=+;%=_ ")]
        [InlineData(null)]
        [InlineData("DROP DATABASE")]
        [InlineData("OR 1=1")]
        [InlineData("aaaaaaaaaaaerfgaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        [InlineData("😊")]
        public async Task Operation_WhenConfirmRequestIdInvalid_ReturnBadRequest(string requestId)
        {
            // Arrange
            await RegistrationAndAuthorization();

            // Act
            var confirmResponse = await _client.PostAsync($"/api/operations?requestId={requestId}", new { });

            // Assert
            confirmResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Operation_WhenOperationCodeIsEmpty_ReturnBadRequest()
        {
            await RegistrationAndAuthorization();

            var request = CreateOperationRequest("");

            var response = await _client.PutAsync("/api/operations", request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Operation_WhenUnauthorized_ReturnBadRequest()
        {
            var response = await _client.GetAsync("/api/operations");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}