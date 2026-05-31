using System.Net;
using FluentAssertions;
using iTesterAutotests.Models.Operations;
using iTesterAutotests.TestHelpers.Api;
using Polly;

namespace iTesterAutotests.Tests.Operations
{
    [Collection("API")]
    public class AccountTransfer : Helper
    {
        public AccountTransfer(ApiFixture fixture) : base(fixture)
        {

        }

        //
        // Конкретная операция (reg + auth -> setToken -> operation(codeOp))
        //

        [Fact]
        public async Task AccountTransferOperation_WhenOperationCodeIsValid_ReturnOk()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var operationRequest = CreateOperationRequest(AccountTransferOperationCode);

            // Act
            var operationResponse = await _client.PutAsync("/api/operations", operationRequest);
            var operation = await _client.ReadAsAsync<OperationResponse>(operationResponse);

            // Assert
            var operationResponseBody = await operationResponse.Content.ReadAsStringAsync();
            operationResponse.StatusCode.Should().Be(HttpStatusCode.OK, operationResponseBody);

            operation.Should().NotBeNull();
            operation!.OperationCode.Should().Be(AccountTransferOperationCode);
            operation.RequestId.Should().BeGreaterThan(0);
            operation.Name.Should().NotBeNullOrWhiteSpace();
        }

        //
        // Перевод другому юзеру 
        // (юзер 1 - sender)
        // (юзер 2 - receiver) 
        // (createSender -> createReceiver -> transfer)
        //

        [Fact]
        public async Task AccountTransferOperation_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            var sender = await CreateSender();
            var receiver = await CreateReceiver();

            var transferRequest = CreateOperationRequest(AccountTransferOperationCode);

            _client.SetBearerToken(receiver.AccessToken);
            var startBalanceReceiver = await GetBalance();

            _client.SetBearerToken(sender.AccessToken);
            var startBalanceSender = await GetBalance();

            // Act
            var transferResponse = await _client.PutAsync("/api/operations", transferRequest);

            var transferOperation = await _client.ReadAsAsync<OperationResponse>(transferResponse);

            var sourceAccountValue = transferOperation!.StepParams.Single(x => x.Identifier == "SourceAccount").Values!.First();

            var transferParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "SourceAccount",
                    Value = sourceAccountValue
                },
                new OperationValueRequest
                {
                    Identifier = "ReceiverAccount",
                    Value = receiver.AccountNumber
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = "525"
                },
                new OperationValueRequest
                {
                    Identifier = "Comment",
                    Value = "hello"
                }
            };

            //var transferPatchResponse = await SimpleRetryPolicy.ExecuteAsync(() =>_client.PatchAsync($"/api/operations?requestId={transferOperation.RequestId}", transferParams));
            //var transferPatchResponse = await _client.PatchAsync($"/api/operations?requestId={transferOperation.RequestId}", transferParams);
            var transferPatchResponse = await SimplePatchPolicy.ExecuteAsync(() =>_client.PatchAsync($"/api/operations?requestId={transferOperation.RequestId}", transferParams));
            var completedTransferOperation = await _client.ReadAsAsync<OperationResponse>(transferPatchResponse);

            var transferConfirmResponse = await _client.PostAsync($"/api/operations?requestId={completedTransferOperation.RequestId}", new { });
            var confirmedTransferOperation = await _client.ReadAsAsync<OperationResponse>(transferConfirmResponse);

            // Assert
            var transferResponseBody = await transferResponse.Content.ReadAsStringAsync();
            transferResponse.StatusCode.Should().Be(HttpStatusCode.OK, transferResponseBody);

            transferOperation.Should().NotBeNull();

            var transferPatchResponseBody = await transferPatchResponse.Content.ReadAsStringAsync();
            transferPatchResponse.StatusCode.Should().Be(HttpStatusCode.OK, transferPatchResponseBody);

            completedTransferOperation.Should().NotBeNull();
            completedTransferOperation!.IsFinished.Should().BeTrue();

            var transferConfirmResponseBody = await transferConfirmResponse.Content.ReadAsStringAsync();
            transferConfirmResponse.StatusCode.Should().Be(HttpStatusCode.OK, transferConfirmResponseBody);

            confirmedTransferOperation.Should().NotBeNull();
            confirmedTransferOperation!.OperationCode.Should().Be(AccountTransferOperationCode);
            confirmedTransferOperation.RequestId.Should().Be(transferOperation.RequestId);
            confirmedTransferOperation.IsConfirmed.Should().BeTrue();

            _client.SetBearerToken(sender.AccessToken);
            var finalBalanceSender = await GetBalance();

            _client.SetBearerToken(receiver.AccessToken);
            var finalBalanceReceiver = await GetBalance();

            finalBalanceSender.Should().Be(startBalanceSender - 525);
            finalBalanceReceiver.Should().Be(startBalanceReceiver + 525);
        }

        private static readonly IAsyncPolicy<HttpResponseMessage> SimpleRetryPolicy =
    Policy.HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
        .WaitAndRetryAsync(3, _ => TimeSpan.FromMilliseconds(300));

        private static readonly IAsyncPolicy<HttpResponseMessage> SimplePatchPolicy =
    Policy.HandleResult<HttpResponseMessage>(r => r.StatusCode != HttpStatusCode.OK)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: _ => TimeSpan.FromMilliseconds(300));

        [Fact] // отправили самому себе на тот же счет (500 ?)
        public async Task AccountTransferOperation_WhenSenderAccountIsReceiver_ReturnBadRequest()
        {
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var transferRequest = await _client.PutAsync("/api/operations", CreateOperationRequest(AccountTransferOperationCode));
            var operation = await _client.ReadAsAsync<OperationResponse>(transferRequest);

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "SourceAccount",
                    Value = sender.AccountNumber
                },
                new OperationValueRequest
                {
                    Identifier = "ReceiverAccount",
                    Value = sender.AccountNumber
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = "1000"
                }
            };

            var response = await _client.PatchAsync($"/api/operations?requestId={operation.RequestId}", stepParams);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory] // образец счета 40800726712678560832
        [InlineData("0")]
        [InlineData("")] 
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
        [InlineData("😊😊😊😊")] 
        [InlineData(null)] 
        [InlineData("999999999999999999999999999999999999999999999999999999999999999999999999999")]
        public async Task AccountTransferOperation_WhenReceiverAccountDoesNotExist_ReturnBadRequest(string receiverAccount)
        {
            // Arrange
            var sender = await CreateSender();
            _client.SetBearerToken(sender.AccessToken);

            var transferRequest = CreateOperationRequest(AccountTransferOperationCode);

            // Act
            var transferResponse = await _client.PutAsync("/api/operations", transferRequest);

            var transferOperation = await _client.ReadAsAsync<OperationResponse>(transferResponse);

            var response = await _client.PatchAsync($"/api/operations?requestId={transferOperation.RequestId}", stepParams);

            transferOperation.Should().NotBeNull();

            var sourceAccountValue = transferOperation!.StepParams.Single(x => x.Identifier == "SourceAccount").Values!.First();

            var stepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "SourceAccount",
                    Value = sourceAccountValue
                },
                new OperationValueRequest
                {
                    Identifier = "ReceiverAccount",
                    Value = receiverAccount
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = "500"
                }
            };

            // Assert
            var transferResponseBody = await transferResponse.Content.ReadAsStringAsync();
            transferResponse.StatusCode.Should().Be(HttpStatusCode.OK, transferResponseBody);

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
        public async Task AccountTransferOperation_WhenRequestIdInvalid_ReturnBadRequest(string requestId)
        {
            // Arrange
            var sender = await CreateSender();
            var receiver = await CreateReceiver();

            _client.SetBearerToken(sender.AccessToken);

            var transferRequest = CreateOperationRequest(AccountTransferOperationCode);

            // Act
            var transferResponse = await _client.PutAsync("/api/operations", transferRequest);
           
            var transferOperation = await _client.ReadAsAsync<OperationResponse>(transferResponse);

            var sourceAccountValue = transferOperation!.StepParams.Single(x => x.Identifier == "SourceAccount").Values!.First();

            var transferParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "SourceAccount",
                    Value = sourceAccountValue
                },
                new OperationValueRequest
                {
                    Identifier = "ReceiverAccount",
                    Value = receiver.AccountNumber
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = "500"
                },
                new OperationValueRequest
                {
                    Identifier = "Comment",
                    Value = "hello"
                }
            };

            var response = await _client.PatchAsync($"/api/operations?requestId={requestId}", transferParams);

            // Assert
            var transferResponseBody = await transferResponse.Content.ReadAsStringAsync();
            transferResponse.StatusCode.Should().Be(HttpStatusCode.OK, transferResponseBody);

            transferOperation.Should().NotBeNull();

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
        public async Task AccountTransferOperation_WhenBalanceIsZero_ReturnBadRequest(string balance)
        {
            // Arrange
            var accessToken = await RegistrationAndAuthorizationClient();

            await AccountOpenOperation();

            var accountNumber = await GetCurrentUserAccountNumber();

            var sender = new ClientOperationContext
            {
                AccessToken = accessToken,
                AccountNumber = accountNumber
            };

            var receiver = await CreateReceiver();

            _client.SetBearerToken(sender.AccessToken);

            var transferRequest = CreateOperationRequest(AccountTransferOperationCode);

            // Act
            var transferResponse = await _client.PutAsync("/api/operations", transferRequest);
            
            var transferOperation = await _client.ReadAsAsync<OperationResponse>(transferResponse);
            
            var sourceAccountValue = transferOperation!.StepParams.Single(x => x.Identifier == "SourceAccount").Values!.First();

            var transferParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "SourceAccount",
                    Value = sourceAccountValue
                },
                new OperationValueRequest
                {
                    Identifier = "ReceiverAccount",
                    Value = receiver.AccountNumber
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = "500"
                },
                new OperationValueRequest
                {
                    Identifier = "Comment",
                    Value = "hello"
                }
            };

            var response = await _client.PatchAsync($"/api/operations?requestId={transferOperation.RequestId}", transferParams);

            // Assert
            var transferResponseBody = await transferResponse.Content.ReadAsStringAsync();
            transferResponse.StatusCode.Should().Be(HttpStatusCode.OK, transferResponseBody);

            transferOperation.Should().NotBeNull();

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        private async Task<double> GetBalance()
        {
            var balanceResponse = await _client.GetAsync("/api/accounts");
            var balanceResponseBody = await balanceResponse.Content.ReadAsStringAsync();
            balanceResponse.StatusCode.Should().Be(HttpStatusCode.OK, balanceResponseBody);

            var balanceRequest = await _client.ReadAsAsync<AccountResponse[]>(balanceResponse);
            balanceRequest.Should().NotBeNull();
            var balance = balanceRequest.Single().Balance;
            return balance;
        }
    }
}
