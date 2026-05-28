using System.Net;
using FluentAssertions;
using iTesterAutotests.Models.Operations;
using iTesterAutotests.TestHelpers.Api;

namespace iTesterAutotests.Tests.Operations
{
    [Collection("API")]
    public class CardOrder : Helper 
    {
        public CardOrder(ApiFixture fixture) : base(fixture)
        {

        }

        //
        // Конкретная операция (reg + auth -> setToken -> operation(codeOp))
        //

        [Fact]
        public async Task CardOrderOperation_WhenOperationCodeIsValid_ReturnOk()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var operationRequest = CreateOperationRequest(CardOrderOperationCode);

            // Act
            var operationResponse = await _client.PutAsync("/api/operations", operationRequest);

            // Assert
            var operationResponseBody = await operationResponse.Content.ReadAsStringAsync();
            operationResponse.StatusCode.Should().Be(HttpStatusCode.OK, operationResponseBody);

            var operation = await _client.ReadAsAsync<OperationResponse>(operationResponse);

            operation.Should().NotBeNull();
            operation!.OperationCode.Should().Be(CardOrderOperationCode);
            operation.RequestId.Should().BeGreaterThan(0);
            operation.Name.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task CardOrderOperation_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            await RegistrationAndAuthorization();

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

            // Act 
            var cardOrderRequest = CreateOperationRequest(CardOrderOperationCode);

            var cardOrderResponse = await _client.PutAsync("/api/operations", cardOrderRequest);
            
            var startOperation = await _client.ReadAsAsync<OperationResponse>(cardOrderResponse);

            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", operationParams);
            var completedOperation = await _client.ReadAsAsync<OperationResponse>(patchResponse);

            var confirmResponse = await _client.PostAsync($"/api/operations?requestId={completedOperation.RequestId}", new { });
            var confirmedOperation = await _client.ReadAsAsync<OperationResponse>(confirmResponse);

            // Assert
            var cardOrderResponseBody = await cardOrderResponse.Content.ReadAsStringAsync();
            cardOrderResponse.StatusCode.Should().Be(HttpStatusCode.OK, cardOrderResponseBody);
            startOperation.Should().NotBeNull();

            var patchResponseBody = await patchResponse.Content.ReadAsStringAsync();
            patchResponse.StatusCode.Should().Be(HttpStatusCode.OK, patchResponseBody);

            completedOperation.Should().NotBeNull();
            completedOperation!.IsFinished.Should().BeTrue();

            var confirmResponseBody = await confirmResponse.Content.ReadAsStringAsync();
            confirmResponse.StatusCode.Should().Be(HttpStatusCode.OK, confirmResponseBody);

            confirmedOperation.Should().NotBeNull();

            await WaitForCardCreated();

            var cardRequest = await _client.GetAsync("/api/cards");
            var cards = await _client.ReadAsAsync<CardResponse[]>(cardRequest);
            cards.Should().NotBeEmpty();
            cards.First().State.Should().Be("Created");
        }

        private async Task WaitForCardCreated()
        {
            int index = 300; 
            for (int i = 0; i < index; i++)
            {
                var response = await _client.GetAsync("/api/cards");
                response.StatusCode.Should().Be(HttpStatusCode.OK);

                var cards = await _client.ReadAsAsync<CardResponse[]>(response);

                if (cards.Any())
                        return;

                await Task.Delay(1000);
            }

            throw new Exception("Карта не Active");
        }


        [Fact]
        public async Task CardOrderOperation_WhenProgramTypeIsMissing_ReturnBadRequest()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(CardOrderOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            var operationParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Product",
                    Value = "Дебетовая карта"
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", operationParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task CardOrderOperation_WhenProductMissing_ReturnBadRequest()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(CardOrderOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            var operationParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "ProgramType",
                    Value = "МИР"
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", operationParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("дебетовая карта")]
        [InlineData("КРЕДИТНАЯ КАРТА")]
        [InlineData("Debit Card")]
        [InlineData(" ")]
        [InlineData("2175978")]
        [InlineData("-13689")]
        [InlineData("№;%:;?")]
        [InlineData(null)]
        [InlineData(" Дебетовая карта")]
        [InlineData("Кредитная карта ")]
        [InlineData("Money?")]
        [InlineData("SELECT * FROM clients")]
        [InlineData("OR 1=1")]
        [InlineData("😊")]
        [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public async Task CardOrderOperation_WhenProductIsIncorrect_ReturnBadRequest(string product)
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(CardOrderOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            var operationParams = new List<OperationValueRequest>
            {
                new OperationValueRequest
                {
                    Identifier = "Product",
                    Value = product
                },
                new OperationValueRequest
                {
                    Identifier = "ProgramType",
                    Value = "МИР"
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", operationParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("Мир")]
        [InlineData(" Visa")]
        [InlineData("Mastercard ")]
        [InlineData("Маестро")]
        [InlineData("Кредитная карта")]
        [InlineData(" ")]
        [InlineData("DROP DATABASE")]
        [InlineData("OR 1=1")]
        [InlineData("21759546578")]
        [InlineData("-4")]
        [InlineData("№;%№%::;?")]
        [InlineData(null)]
        [InlineData("😊😊")]
        [InlineData("aaaaaaaaaaaerfgaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public async Task CardOrderOperation_WhenProgramTypeIsIncorrect_ReturnBadRequest(string product)
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(CardOrderOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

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
                    Value = product
                }
            };

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={startOperation!.RequestId}", operationParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData("99999")]
        [InlineData("1234")]
        [InlineData("123456")]
        [InlineData("requestId")]
        [InlineData("кирилица")]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("     ")]
        [InlineData("-26534")]
        [InlineData("+!@=_ ")]
        [InlineData(null)]
        [InlineData("DROP DATABASE")]
        [InlineData("OR 1=1")]
        [InlineData("aaaaaaaaaaaerfgaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        [InlineData("😊😊😊")]
        public async Task CardOrderOperation_WhenRequestIdIsInvalid_ReturnBadRequest(string requestId)
        {
            // Arrange
            await RegistrationAndAuthorization();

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

            // Act
            var patchResponse = await _client.PatchAsync($"/api/operations?requestId={requestId}", operationParams);

            // Assert
            patchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact] // пришло 500
        public async Task CardOrderOperation_WhenConfirmWithoutPatch_ReturnBadRequest()
        {
            // Arrange
            await RegistrationAndAuthorization();

            var startResponse = await _client.PutAsync("/api/operations", CreateOperationRequest(CardOrderOperationCode));
            var startOperation = await _client.ReadAsAsync<OperationResponse>(startResponse);

            // Act
            var confirmResponse = await _client.PostAsync($"/api/operations?requestId={startOperation!.RequestId}", new { });

            // Assert
            confirmResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}