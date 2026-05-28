using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iTesterAutotests.Models.Operations
{
    public class CardResponse
    {
        public int Id { get; set; }
        public AccountResponse Account { get; set; }
        public ClientResponse Client { get; set; }
        public string CardProgram { get; set; }
        public ProductResponse Product { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Month { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public bool PinRequired { get; set; }
        public string State { get; set; } = string.Empty;
    }
}
