using System.Net;
using FluentAssertions;
using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.Models.Operations;
using iTesterAutotests.TestHelpers.Api;

namespace iTesterAutotests.Tests.Operations
{
    [Collection("API")]
    public class AccountOpen : Helper
    {
        public AccountOpen(ApiFixture fixture) : base(fixture)
        {

        }

        //
        // Конкретная операция (reg + auth -> setToken -> operation(codeOp))
        //

        [Fact]
        public async Task AccountOpenOperation_WhenOperationCodeIsValid_ReturnOk()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var operationRequest = CreateOperationRequest(AccountOpenOperationCode);

            // Act
            var operationResponse = await _client.PutAsync("/api/operations", operationRequest);

            // Assert
            var operationResponseBody = await operationResponse.Content.ReadAsStringAsync();
            operationResponse.StatusCode.Should().Be(HttpStatusCode.OK, operationResponseBody);

            var operation = await _client.ReadAsAsync<OperationResponse>(operationResponse);

            operation.Should().NotBeNull();
            operation!.OperationCode.Should().Be(AccountOpenOperationCode);
            operation.RequestId.Should().BeGreaterThan(0);
            operation.Name.Should().NotBeNullOrWhiteSpace();
        }

        //
        // Открыть счет (reg + auth -> openAccount)
        //

        [Fact]
        public async Task AccountOpenOperation_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "AccountType",
                    Value = "Текущий счёт"
                },
                new OperationValueRequest
                {
                    Identifier = "Currency",
                    Value = "Российский Рубль"
                }
            };

            // Act 
            var openRequest = CreateOperationRequest(AccountOpenOperationCode);

            var openResponse = await _client.PutAsync("/api/operations", openRequest);
            var openOperation = await _client.ReadAsAsync<OperationResponse>(openResponse);

            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={openOperation!.RequestId}", stepParams);

            var completedOperation = await _client.ReadAsAsync<OperationResponse>(patchResponse);

            var confirmResponse = await _client.PostAsync($"/api/operations?requestId={completedOperation.RequestId}", new { });

            var confirmedOperation = await _client.ReadAsAsync<OperationResponse>(confirmResponse);

            // Assert
            var openResponseBody = await openResponse.Content.ReadAsStringAsync();
            openResponse.StatusCode.Should().Be(HttpStatusCode.OK, openResponseBody);

            openOperation.Should().NotBeNull();

            var patchResponseBody = await patchResponse.Content.ReadAsStringAsync();
            patchResponse.StatusCode.Should().Be(HttpStatusCode.OK, patchResponseBody);

            completedOperation.Should().NotBeNull();
            completedOperation!.IsFinished.Should().BeTrue();

            var confirmResponseBody = await confirmResponse.Content.ReadAsStringAsync();
            confirmResponse.StatusCode.Should().Be(HttpStatusCode.OK, confirmResponseBody);

            confirmedOperation.Should().NotBeNull();
            confirmedOperation!.IsConfirmed.Should().BeTrue();

            var accountsFirstOpen = await _client.GetAsync("/api/accounts");
            var accountsFirstOpenBody = await _client.ReadAsAsync<AccountResponse[]>(accountsFirstOpen);
            accountsFirstOpenBody.Should().NotBeEmpty();
            accountsFirstOpenBody.First().State.Should().Be("Active");
        }

        [Fact]
        public async Task AccountOpenOperation_WhenAccountTypeMissing_ReturnBadRequest()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountOpenOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Currency",
                    Value = "Российский Рубль"
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", stepParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task AccountOpenOperation_WhenCurrencyMissing_ReturnBadRequest()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountOpenOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "AccountType",
                    Value = "Текущий счёт"
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", stepParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory] // все тесты 200 ??
        [InlineData("текущий счет")]
        [InlineData("НАКОПИТЕЛЬНЫЙ СЧЕТ")]
        [InlineData("Текущийсчет")]
        [InlineData(" Текущий счет")]
        [InlineData("Накопительный счет ")]
        [InlineData("Российский Рубль")]
        [InlineData(" ")] // 400
        [InlineData("MyAccount")]
        [InlineData("DROP DATABASE")]
        [InlineData("OR 1=1")]
        [InlineData("67754352")]
        [InlineData("-4")]
        [InlineData("№;%№%::;?")]
        [InlineData(null)]
        [InlineData("😊😊")]
        [InlineData("aaaaaaaaaaaerfgaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public async Task AccountOpenOperation_WhenAccountTypeIsIncorrect_ReturnBadRequest(string accountType)
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountOpenOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "AccountType",
                    Value = accountType
                },
                new OperationValueRequest
                {
                    Identifier = "Currency",
                    Value = "Российский Рубль"
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", stepParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("Текущий счет")]
        [InlineData("Dollar USA")]
        [InlineData("Российский Рубль ")]
        [InlineData(" Евро")]
        [InlineData("КитайскийЮань")]
        [InlineData(" ")]
        [InlineData("SELECT * FROM users")]
        [InlineData("OR 1=1")]
        [InlineData("009876463")]
        [InlineData("-4354")]
        [InlineData("№__-^&%;?")]
        [InlineData(null)]
        [InlineData("😊😊😊")]
        [InlineData("aaaaaaaafegrthrytaaaaerfgaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public async Task AccountOpenOperation_WhenCurrencyIsIncorrect_ReturnBadRequest(string currency)
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountOpenOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "AccountType",
                    Value = "Текущий счет"
                },
                new OperationValueRequest
                {
                    Identifier = "Currency",
                    Value = currency
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", stepParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact] // пришло 500
        public async Task AccountOpenOperation_WhenConfirmWithoutPatch_ReturnBadRequest()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountOpenOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            // Act
            var confirmResponse = await _client.PostAsync($"/api/operations?requestId={startOperation!.RequestId}", new { });

            // Assert
            confirmResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        private async Task AccountOpenOperation()
        {
            
        }
    }
}