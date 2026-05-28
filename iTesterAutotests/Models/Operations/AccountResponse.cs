namespace iTesterAutotests.Models.Operations
{
    public class AccountResponse
    {
        public int Id { get; set; }
        public ClientResponse Client { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Currency { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double Balance { get; set; }
        public string State { get; set; } = string.Empty;
    }

    public class ClientResponse
    {
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Sex { get; set; } = string.Empty;
        public DateTime Birthdate { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsMustChangePassword { get; set; }
    }
}