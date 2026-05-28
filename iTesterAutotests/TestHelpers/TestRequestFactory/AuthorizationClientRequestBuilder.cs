using iTesterAutotests.Models.Authorizations;
using iTesterAutotests.Models.Registrations;

namespace iTesterAutotests.TestHelpers.TestRequestFactory
{
    public class AuthorizationClientRequestBuilder
    {
        private readonly AuthorizationClientRequest _model;

        public AuthorizationClientRequestBuilder(RegistrationClientRequest regRequest)
        {
            _model = new AuthorizationClientRequest
            {
                Login = regRequest.Login,
                Password = regRequest.Password
            };
        }
        public AuthorizationClientRequestBuilder()
        {
            _model = new AuthorizationClientRequest
            {
                Login = "valid_login29067",
                Password = "ValidPassword123!"
            };
        }

        public AuthorizationClientRequestBuilder WithLogin(string login)
        {
            _model.Login = login;
            return this;
        }

        public AuthorizationClientRequestBuilder WithPassword(string password)
        {
            _model.Password = password;
            return this;
        }

        public AuthorizationClientRequestBuilder WithoutLogin()
        {
            _model.Login = "";
            return this;
        }

        public AuthorizationClientRequestBuilder WithoutPassword()
        {
            _model.Password = "";
            return this;
        }

        public AuthorizationClientRequest Build() => new AuthorizationClientRequest
        {
            Login = _model.Login,
            Password = _model.Password
        };
    }

}