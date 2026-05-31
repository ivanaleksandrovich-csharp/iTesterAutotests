using FluentAssertions;
using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.Models.Operations;
using iTesterAutotests.TestHelpers.Api;
using iTesterAutotests.TestHelpers.TestRequestFactory;
using System.Net;

namespace iTesterAutotests.Tests.Operations
{
    [Collection("API")]
    public class AccountRefill : Helper
    {
        public AccountRefill(ApiFixture fixture) : base(fixture)
        {

        }

        //
        // Конкретная операция (reg + auth -> setToken -> operation(codeOp))
        //

        [Fact]
        public async Task AccountRefillOperation_WhenOperationCodeIsValid_ReturnOk()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var operationRequest = CreateOperationRequest(AccountRefillOperationCode);

            // Act
            var operationResponse = await _client.PutAsync("/api/operations", operationRequest);

            // Assert
            var operationResponseBody = await operationResponse.Content.ReadAsStringAsync();
            operationResponse.StatusCode.Should().Be(HttpStatusCode.OK, operationResponseBody);

            var operation = await _client.ReadAsAsync<OperationResponse>(operationResponse);

            operation.Should().NotBeNull();
            operation!.OperationCode.Should().Be(AccountRefillOperationCode);
            operation.RequestId.Should().BeGreaterThan(0);
            operation.Name.Should().NotBeNullOrWhiteSpace();
        }

        //
        // Пополнить счет (reg + auth -> openAccount -> refill)
        //

        [Fact]
        public async Task AccountRefillOperation_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            var accessToken = await RegistrationAndAuthorizationClient();

            await AccountOpenOperation();

            var accountNumber = await GetCurrentUserAccountNumber();

            // Act + Assert
            await AccountRefillOperation(accountNumber, "2500");
        }

        [Theory] // указали невалидную сумму пополнения (падают с 500 ой)
        [InlineData("0")] // 400
        [InlineData("-13240")] 
        [InlineData("+13240")] // 400
        [InlineData("abc")]
        [InlineData("привет")]
        [InlineData(" ")]
        [InlineData("0000000")] // 400
        [InlineData("03449")] // 400
        [InlineData("0.00040")]
        [InlineData("0,00039")]
        [InlineData("+__-")]
        [InlineData("SELECT * FROM users")]
        [InlineData("😊😊😊😊😊😊")]
        [InlineData(null)]
        [InlineData("99999999999999999999999999999999999999999999999999")]
        public async Task AccountRefillOperation_WhenDataIsInvalid_ReturnBadRequest(string amount)
        {
            // Arrange
            var accessToken = await RegistrationAndAuthorizationClient();

            await AccountOpenOperation();

            var accountNumber = await GetCurrentUserAccountNumber();

            // Act + Assert
            await AccountRefillOperation(accountNumber, amount);
        }

        [Fact] // не указали сумму 
        public async Task AccountRefillOperation_WhenAmountIsMissing_ReturnBadRequest()
        {
            // Arrange
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var refillRequest = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountRefillOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(refillRequest);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Account",
                    Value = sender.AccountNumber
                }
            };

            // Act
            var response = await _client.PatchAsync($"/api/operations?requestId={operation.RequestId}", stepParams);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory] // указали невалидную сумму перевода (приходят 500-ые)
        [InlineData("0")]
        [InlineData("-100")] // 400
        [InlineData("abc")]
        [InlineData("привет")]
        [InlineData(" ")] // 400
        [InlineData("000000000")]
        [InlineData("0120")]
        [InlineData("0.00001")]
        [InlineData("0,00001")]
        [InlineData("+")]
        [InlineData("SELECT * FROM users")]
        [InlineData("😊")]
        [InlineData(null)]
        [InlineData("99999999999999999999999999999999999999999999999999")]
        public async Task AccountRefillOperation_WhenAmountIsInvalid_ReturnBadRequest(string amount)
        {
            // Arrange
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var refillRequest = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountRefillOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(refillRequest);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Account",
                    Value = sender.AccountNumber
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = amount
                }
            };

            // Act
            var response = await _client.PatchAsync($"/api/operations?requestId={operation.RequestId}", stepParams);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task AccountRefillOperation_WhenAccountIsMissing_ReturnBadRequest()
        {
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var start = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountRefillOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(start);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = "1000"
                }
            };

            var response = await _client.PatchAsync($"/api/operations?requestId={operation.RequestId}", stepParams);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("0")]
        [InlineData("-100")] // 400
        [InlineData("1234")]
        [InlineData("23456")]
        [InlineData("23.456")]
        [InlineData("345678")] // 400
        [InlineData("000000000")]
        [InlineData(" ")]
        [InlineData("+-#$")]
        [InlineData("SELECT * FROM users")]
        [InlineData("hello")]
        [InlineData("привет")]
        [InlineData("😊")]
        [InlineData(null)]
        [InlineData("99999999999999999999999999999999999999999999999999")]
        public async Task AccountRefillOperation_WhenRequestIdInvalid_ReturnBadRequest(string requestId)
        {
            // Arrange
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var refillRequest = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountRefillOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(refillRequest);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Account",
                    Value = sender.AccountNumber
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = "1300"
                }
            };

            // Act
            var response = await _client.PatchAsync($"/api/operations?requestId={requestId}", stepParams);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact] // 500 ая
        public async Task AccountRefillOperation_WhenConfirmWithoutPatch_ReturnBadRequest()
        {
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var start = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountRefillOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(start);

            var confirm = await _client.PostAsync($"/api/operations?requestId={operation.RequestId}", new { });

            confirm.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory] // образец счета 40800726712678560832
        [InlineData("0")]
        [InlineData("")] // 400 ?
        [InlineData("-132042523532532532350")] 
        [InlineData("408007267126785608321")]
        [InlineData("4080072671267856083")]
        [InlineData("40800726712 78560832")] 
        [InlineData("40800726712a78560832")] 
        [InlineData("00000000000000000000")]
        [InlineData("aaaaaaaaaaaaaaaaaaaa")]
        [InlineData("account")]
        [InlineData("SELECT * FROM users")]
        [InlineData("СЧЕТ")]
        [InlineData("привет")]
        [InlineData("😊😊😊😊")] // 500 ?
        [InlineData(null)] // 400 ?
        [InlineData("999999999999999999999999999999999999999999999999999999999999999999999999999")]
        public async Task AccountRefillOperation_WhenAccountDoesNotExist_ReturnBadRequest(string account)
        {
            // Arrange
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var start = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountRefillOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(start);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest 
                { 
                    Identifier = "Account", 
                    Value = account 
                },
                new OperationValueRequest 
                { 
                    Identifier = "Amount", 
                    Value = "1580" 
                }
            };

            // Act
            var response = await _client.PatchAsync($"/api/operations?requestId={operation.RequestId}", stepParams);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact] // 500
        public async Task AccountRefillOperation_WhenAccountBelongsToAnotherUser_ReturnBadRequest()
        {
            // Arrange
            var sender = await CreateSender();
            var receiver = await CreateReceiver();

            _client.SetBearerToken(sender.AccessToken);

            var start = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountRefillOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(start);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest 
                { 
                    Identifier = "Account", 
                    Value = receiver.AccountNumber 
                },
                new OperationValueRequest 
                { 
                    Identifier = "Amount", Value = "800" 
                }
            };

            // Act
            var response = await _client.PatchAsync($"/api/operations?requestId={operation.RequestId}", stepParams);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
