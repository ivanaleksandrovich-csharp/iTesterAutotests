using System.Net;
using FluentAssertions;
using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.Models.Operations;
using iTesterAutotests.TestHelpers.TestRequestFactory;

namespace iTesterAutotests.TestHelpers.Api
{
    public abstract class Helper
    {
        protected readonly ApiClient _client;

        protected const string AccountOpenOperationCode = "AccountOpen";
        protected const string AccountRefillOperationCode = "AccountRefill";
        protected const string AccountTransferOperationCode = "AccountTransfer";
        protected const string CardOrderOperationCode = "CardOrder";

        protected Helper(ApiFixture fixture)
        {
            _client = fixture.Client;
        }

        protected OperationRequest CreateOperationRequest(string operationCode = "")
        {
            return new OperationRequest
            {
                OperationCode = operationCode
            };
        }
        protected async Task RegistrationAndAuthorization()
        {
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).Build();

            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);
            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.OK, authResponseBody);

            var tokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(authResponse);
            tokens.Should().NotBeNull();
            tokens!.AccessToken.Should().NotBeNullOrWhiteSpace();

            _client.SetBearerToken(tokens.AccessToken);
        }
        protected async Task<string> GetCurrentUserAccountNumber()
        {
            var accountResponse = await _client.GetAsync("/api/accounts");
            var accountResponseBody = await accountResponse.Content.ReadAsStringAsync();
            accountResponse.StatusCode.Should().Be(HttpStatusCode.OK, accountResponseBody);

            var accounts = await _client.ReadAsAsync<List<AccountResponse>>(accountResponse);
            accounts.Should().NotBeNull();
            accounts!.Should().NotBeEmpty();

            return accounts.Single().Number;
        }
        protected async Task<string> RegistrationAndAuthorizationClient()
        {
            var regRequest = new RegistrationClientRequestBuilder().Build();
            var authRequest = new AuthorizationClientRequestBuilder(regRequest).Build();

            var regResponse = await _client.PutAsync("/api/clients", regRequest);
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, regResponseBody);

            var authResponse = await _client.PostAsync("/api/authorization/token", authRequest);
            var authResponseBody = await authResponse.Content.ReadAsStringAsync();
            authResponse.StatusCode.Should().Be(HttpStatusCode.OK, authResponseBody);

            var tokens = await _client.ReadAsAsync<AuthorizationClientTokensResponse>(authResponse);
            tokens.Should().NotBeNull();
            tokens!.AccessToken.Should().NotBeNullOrWhiteSpace();

            _client.SetBearerToken(tokens.AccessToken);

            return tokens.AccessToken;
        }
        protected async Task AccountOpenOperation()
        {
            var openRequest = CreateOperationRequest(AccountOpenOperationCode);

            var openResponse = await _client.PutAsync("/api/operations", openRequest);
            var openResponseBody = await openResponse.Content.ReadAsStringAsync();
            openResponse.StatusCode.Should().Be(HttpStatusCode.OK, openResponseBody);

            var openOperation = await _client.ReadAsAsync<OperationResponse>(openResponse);
            openOperation.Should().NotBeNull();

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

            var patchResponse = await _client.PatchAsync(
                $"/api/operations?requestId={openOperation!.RequestId}",
                stepParams);

            var patchResponseBody = await patchResponse.Content.ReadAsStringAsync();
            patchResponse.StatusCode.Should().Be(HttpStatusCode.OK, patchResponseBody);

            var completedOperation = await _client.ReadAsAsync<OperationResponse>(patchResponse);
            completedOperation.Should().NotBeNull();
            completedOperation!.IsFinished.Should().BeTrue();

            var confirmResponse = await _client.PostAsync(
                $"/api/operations?requestId={completedOperation.RequestId}",
                new { });

            var confirmResponseBody = await confirmResponse.Content.ReadAsStringAsync();
            confirmResponse.StatusCode.Should().Be(HttpStatusCode.OK, confirmResponseBody);

            var confirmedOperation = await _client.ReadAsAsync<OperationResponse>(confirmResponse);
            confirmedOperation.Should().NotBeNull();
            confirmedOperation!.IsConfirmed.Should().BeTrue();
        }
        protected async Task CardOrderOperation()
        {
            var cardOrderRequest = CreateOperationRequest(CardOrderOperationCode);

            var cardOrderResponse = await _client.PutAsync("/api/operations", cardOrderRequest);
            var cardOrderResponseBody = await cardOrderResponse.Content.ReadAsStringAsync();
            cardOrderResponse.StatusCode.Should().Be(HttpStatusCode.OK, cardOrderResponseBody);

            var startOperation = await _client.ReadAsAsync<OperationResponse>(cardOrderResponse);
            startOperation.Should().NotBeNull();

            var operationParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Product",
                    Value = "Дебетовая карта"
                },
                new OperationValueRequest
                {
                    Identifier = "ProgramType",
                    Value = "МИР"
                }
            };

            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", operationParams);

            var patchResponseBody = await patchResponse.Content.ReadAsStringAsync();
            patchResponse.StatusCode.Should().Be(HttpStatusCode.OK, patchResponseBody);

            var completedOperation = await _client.ReadAsAsync<OperationResponse>(patchResponse);
            completedOperation.Should().NotBeNull();
            completedOperation!.IsFinished.Should().BeTrue();

            var confirmResponse = await _client.PostAsync($"/api/operations?requestId={completedOperation.RequestId}", new { });

            var confirmResponseBody = await confirmResponse.Content.ReadAsStringAsync();
            confirmResponse.StatusCode.Should().Be(HttpStatusCode.OK, confirmResponseBody);

            var confirmedOperation = await _client.ReadAsAsync<OperationResponse>(confirmResponse);
            confirmedOperation.Should().NotBeNull();
            confirmedOperation!.IsConfirmed.Should().BeTrue();
        }
        protected async Task AccountRefillOperation(string accountNumber, string amount)
        {
            var refillRequest = CreateOperationRequest(AccountRefillOperationCode);

            var refillResponse = await _client.PutAsync("/api/operations", refillRequest);
            var refillResponseBody = await refillResponse.Content.ReadAsStringAsync();
            refillResponse.StatusCode.Should().Be(HttpStatusCode.OK, refillResponseBody);

            var refillOperation = await _client.ReadAsAsync<OperationResponse>(refillResponse);
            refillOperation.Should().NotBeNull();

            var accountStep = refillOperation!.StepParams.Single(x => x.Identifier == "Account");

            var refillAccountValue = accountStep.Values?.Single(x => x.Contains(accountNumber))
                ?? throw new Exception("Счета нет.");

            var refillStepParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Account",
                    Value = refillAccountValue
                },
                new OperationValueRequest
                {
                    Identifier = "Amount",
                    Value = amount
                }
            };

            var refillPatchResponse = await _client.PatchAsync($"/api/operations?requestId={refillOperation.RequestId}", refillStepParams);

            var refillPatchResponseBody = await refillPatchResponse.Content.ReadAsStringAsync();
            refillPatchResponse.StatusCode.Should().Be(HttpStatusCode.OK, refillPatchResponseBody);

            var completedRefillOperation = await _client.ReadAsAsync<OperationResponse>(refillPatchResponse);
            completedRefillOperation.Should().NotBeNull();
            completedRefillOperation!.IsFinished.Should().BeTrue();

            var refillConfirmResponse = await _client.PostAsync($"/api/operations?requestId={completedRefillOperation.RequestId}", new { });

            var refillConfirmResponseBody = await refillConfirmResponse.Content.ReadAsStringAsync();
            refillConfirmResponse.StatusCode.Should().Be(HttpStatusCode.OK, refillConfirmResponseBody);

            var confirmedRefillOperation = await _client.ReadAsAsync<OperationResponse>(refillConfirmResponse);
            confirmedRefillOperation.Should().NotBeNull();
            confirmedRefillOperation!.IsConfirmed.Should().BeTrue();
        }
        protected async Task<ClientOperationContext> CreateSender()
        {
            var accessToken = await RegistrationAndAuthorizationClient();

            await AccountOpenOperation();

            var accountNumber = await GetCurrentUserAccountNumber();

            await AccountRefillOperation(accountNumber, "2500");

            return new ClientOperationContext
            {
                AccessToken = accessToken,
                AccountNumber = accountNumber
            };
        }
        protected async Task<ClientOperationContext> CreateReceiver()
        {
            var accessToken = await RegistrationAndAuthorizationClient();

            await AccountOpenOperation();

            var accountNumber = await GetCurrentUserAccountNumber();

            return new ClientOperationContext
            {
                AccessToken = accessToken,
                AccountNumber = accountNumber
            };
        }
    }
}