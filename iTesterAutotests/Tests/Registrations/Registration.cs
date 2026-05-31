using System.Net;
using FluentAssertions;
using iTesterAutotests.TestHelpers.TestRequestFactory;

namespace iTesterAutotests.Tests.Registrations
{
    [Collection("API")]
    public class Registration
    {
        private readonly ApiClient _client;

        public Registration(ApiFixture fixture)
        {
            _client = fixture.Client;
        }

        [Fact]
        public async Task Registration_WhenDataIsValid_ReturnOk()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var responseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.OK, responseBody);
        }

        // бизнес требования (не понятно какие критерии тестов) ?
        // все ловится на фронте ? негатвный срабатывает только при попытке повторно зарегаться с этого же аккаунта

        [Theory]
        [InlineData("")]
        [InlineData("1")]
        [InlineData("werty")]
        [InlineData("A")]
        [InlineData("!!!!!!!!")]
        [InlineData("1111111111")]
        [InlineData("ﮩ⛔ﮩ꧁ᬊᬁᴀﮩദ്ദി ˉ͈̀꒳ˉ͈́ ☕︎)✧٨ـ")]
        public async Task Registration_WhenPasswordIsIncorrect_ReturnBadRequest(string password)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithPassword(password).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // по хорошему еще узнать появился ли пользователь в бд

            // Assert
            var responseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        // минимальная длина 5 символов ? (нельзя проверить граничные значения)
        [Theory]
        [InlineData(" ")]
        [InlineData("1")]
        [InlineData("😊")]
        [InlineData("абсп")]
        [InlineData("rrr.r")]
        [InlineData(" rrrr")]
        [InlineData("rrrr ")]
        public async Task Registration_WhenLoginIsTooShort_ReturnBadRequest(string login)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithLogin(login).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var responseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        [Theory] // допустим максимум 30 символов, тогда
        [InlineData("ddddddddddddddddddddddddddddddd")] //31 символ 
        [InlineData("dddddddddddddddddddddddddddddd ")]
        [InlineData(" dddddddddddddddddddddddddddddd")]
        [InlineData("                               ")]
        [InlineData("ааааааааааааааааааааааааааааааа")]
        public async Task Registration_WhenLoginIsTooLong_ReturnBadRequest(string login)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithLogin(login).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var responseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        [Theory] // минимальная длина 8 символов (на фронте)
        [InlineData(" ")]
        [InlineData("1")]
        [InlineData("😊")]
        [InlineData("а")]
        [InlineData("rrr")]
        [InlineData("абв")]
        [InlineData("1111111")]
        [InlineData("wefgbnt")]
        [InlineData("wEf4!nT")]
        public async Task Registration_WhenPasswordIsTooShort_ReturnBadRequest(string password)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithPassword(password).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var responseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        [Theory] // на фронте нет максимума
        [InlineData("ddddddddddddddddddddddddddddddd")] //31 символ
        [InlineData("dddddddddddddddddddddddddddddd ")]
        [InlineData(" dddddddddddddddddddddddddddddd")]
        [InlineData("                               ")]
        [InlineData("а21048ааааааа+-аааwbCWUOBbааааа")]
        public async Task Registration_WhenPasswordIsTooLong_ReturnBadRequest(string password)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithPassword(password).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var responseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, responseBody);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("123")]
        [InlineData("...")]
        [InlineData("werty")]
        [InlineData("a1")]
        [InlineData("123abc")]
        [InlineData("ABC")]
        [InlineData("абвгд")]
        [InlineData("Ab")]
        [InlineData("Yф")]
        [InlineData("😊")]
        public async Task Registration_WhenPasswordIsTooEasy_ReturnBadRequest(string password)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithPassword(password).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenClientAlreadyExists_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().Build();

            // Act
            var firstRegResponse = await _client.PutAsync("/api/clients", regRequest);
            var secondRegResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var firstRegResponseBody = await firstRegResponse.Content.ReadAsStringAsync();
            firstRegResponse.StatusCode.Should().Be(HttpStatusCode.OK, firstRegResponseBody);

            var secondRegResponseBody = await secondRegResponse.Content.ReadAsStringAsync();
            secondRegResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, secondRegResponseBody);
        }

        [Fact]
        public async Task Registration_WhenFirstNameIsMissing_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithoutFirstName().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenLoginIsMissing_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithoutLogin().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenPasswordIsMissing_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithoutPassword().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenLastNameIsMissing_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithoutLastName().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenPhoneNumberIsMissing_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithoutPhoneNumber().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenEmailIsMissing_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithoutEmail().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenGenderIsMissing_ReturnBadRequest()
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithoutGender().Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Theory]
        [InlineData("address")]
        [InlineData("@address.com")]
        [InlineData("address@")]
        [InlineData("address.com")]
        [InlineData("address@@mail.com")]
        [InlineData("address@MAIL.COM")]
        [InlineData("address@mailcom")]
        [InlineData("address@mail")]
        [InlineData("address@.com")]
        [InlineData("address@.")]
        [InlineData("@.")]
        [InlineData(" ")]
        [InlineData("OR 1=1")]
        [InlineData(null)]
        [InlineData("😊")]
        [InlineData("@dress@mail.com")]
        [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa@mail.com")]
        public async Task Registration_WhenEmailIsInvalid_ReturnBadRequest(string? email)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithEmail(email).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenEmailAlreadyExists_ReturnBadRequest()
        {
            // Arrange
            string email = $"adress{DateTime.UtcNow.Ticks.ToString()}@mail.com";

            var firstRegRequest = new RegistrationClientRequestBuilder().WithEmail(email).Build();
            var secondRegRequest = new RegistrationClientRequestBuilder().WithEmail(email).Build();

            // Act
            var firstRegResponse = await _client.PutAsync("/api/clients", firstRegRequest);
            var secondRegResponse = await _client.PutAsync("/api/clients", secondRegRequest);

            // Assert
            var firstRegResponseBody = await firstRegResponse.Content.ReadAsStringAsync();
            firstRegResponse.StatusCode.Should().Be(HttpStatusCode.OK, firstRegResponseBody);

            var secondRegResponseBody = await secondRegResponse.Content.ReadAsStringAsync();
            secondRegResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, secondRegResponseBody);
        }

        [Theory]
        [InlineData(" ")]            
        [InlineData("+")]            
        [InlineData("+123")]            
        [InlineData("abcdefghijk")]    
        [InlineData("миьнгюшбнь")]    
        [InlineData(" 79090823")]    
        [InlineData("+89991234567")]   
        [InlineData("!79991234567")]   
        [InlineData("7999123354657456789")]  
        [InlineData("799912335465745678999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999")]  
        [InlineData("+7 999 123 45 45")]
        [InlineData("DROP DATABASE")]
        [InlineData("+7(999)1234545")]     
        [InlineData("+00000000000")]
        [InlineData(null)]
        [InlineData("😊")]     
        public async Task Registration_WhenPhoneNumberIsInvalid_ReturnBadRequest(string? phone)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithPhoneNumber(phone).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenBirthdateIsInFuture_ReturnBadRequest()
        {
            // Arrange
            var birthdate = DateTime.UtcNow.AddYears(1);

            var regRequest = new RegistrationClientRequestBuilder().WithBirthdate(birthdate).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Fact]
        public async Task Registration_WhenBirthdateIsTooOld_ReturnBadRequest()
        {
            // Arrange
            var birthdate = new DateTime(1500, 1, 1);

            var regRequest = new RegistrationClientRequestBuilder().WithBirthdate(birthdate).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("Man")]
        [InlineData("Woman")]
        [InlineData(" Male")]
        [InlineData("DROP DATABASE")]
        [InlineData("Female ")]
        [InlineData("male")]
        [InlineData("мужчина")]
        [InlineData("M")]
        [InlineData("!@#@$")]
        [InlineData("123")]
        [InlineData(null)]
        [InlineData("😊")]
        public async Task Registration_WhenGenderIsInvalid_ReturnBadRequest(string? sex)
        {
            // Arrange
            var regRequest = new RegistrationClientRequestBuilder().WithGender(sex).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        [Theory]
        [InlineData("SELECT * FROM users")]
        [InlineData("DROP DATABASE")]
        [InlineData("OR 1=1")]
        [InlineData("where 1=1")]
        [InlineData("DELETE FROM clients")]
        [InlineData("admin ##")]
        [InlineData("admin --")]
        public async Task Registration_WhenLoginInjection_ReturnBadRequest(string login)
        {
            // Arange
            var regRequest = new RegistrationClientRequestBuilder().WithLogin(login).Build();

            // Act
            var regResponse = await _client.PutAsync("/api/clients", regRequest);

            // Assert
            var regResponseBody = await regResponse.Content.ReadAsStringAsync();
            regResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest, regResponseBody);
        }

        //[Fact]
        //public async Task Registration_ShouldBeStable_OnMultipleRequests()
        //{
        //    for (int i = 0; i < 200; i++)
        //    {
        //        var regRequest = new RegistrationClientRequestBuilder().Build();

        //        var regResponse = await _client.PutAsync("/api/clients", regRequest);

        //        var responseBody = await regResponse.Content.ReadAsStringAsync();
        //        regResponse.StatusCode.Should().Be(HttpStatusCode.OK, responseBody);
        //    }
        //}
    }
}