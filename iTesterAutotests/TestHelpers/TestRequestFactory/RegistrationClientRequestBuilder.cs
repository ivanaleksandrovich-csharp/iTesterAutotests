using iTesterAutotests.Models.Registrations;

namespace iTesterAutotests.TestHelpers.TestRequestFactory
{
    public class RegistrationClientRequestBuilder
    {
        private readonly RegistrationClientRequest _model;

        public RegistrationClientRequestBuilder()
        {
            string random = DateTime.UtcNow.Ticks.ToString();
            _model = new RegistrationClientRequest
            {
                Login = $"autotest_{random}",
                Email = $"autotest_{random}@mail.test",
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                Sex = "Unknown",
                Birthdate = new DateTime(1995, 1, 1),
                PhoneNumber = $"79{random.Substring(2, 8)}6",
                Address = "Moscow",
                Password = "AsdHjKlWV123!234dd"
            };
        }

        public RegistrationClientRequestBuilder WithLogin(string login)
        {
            _model.Login = login;
            return this;
        }
        public RegistrationClientRequestBuilder WithPassword(string password)
        {
            _model.Password = password;
            return this;
        }
        public RegistrationClientRequestBuilder WithEmail(string email)
        {
            _model.Email = email;
            return this;
        }
        public RegistrationClientRequestBuilder WithPhoneNumber(string phone)
        {
            _model.PhoneNumber = phone;
            return this;
        }
        public RegistrationClientRequestBuilder WithGender(string sex)
        {
            _model.Sex = sex;
            return this;
        }
        public RegistrationClientRequestBuilder WithBirthdate(DateTime birthdate)
        {
            _model.Birthdate = birthdate;
            return this;
        }

        public RegistrationClientRequestBuilder WithoutPhoneNumber()
        {
            _model.PhoneNumber = "";
            return this;
        }
        public RegistrationClientRequestBuilder WithoutLogin()
        {
            _model.Login = "";
            return this;
        }
        public RegistrationClientRequestBuilder WithoutPassword()
        {
            _model.Password = "";
            return this;
        }
        public RegistrationClientRequestBuilder WithoutEmail()
        {
            _model.Email = "";
            return this;
        }
        public RegistrationClientRequestBuilder WithoutLastName()
        {
            _model.LastName = "";
            return this;
        }
        public RegistrationClientRequestBuilder WithoutFirstName()
        {
            _model.FirstName = "";
            return this;
        }
        public RegistrationClientRequestBuilder WithoutMiddleName()
        {
            _model.MiddleName = "";
            return this;
        }
        public RegistrationClientRequestBuilder WithoutGender()
        {
            _model.Sex = "";
            return this;
        }

        public RegistrationClientRequest Build() => _model;
    }
}