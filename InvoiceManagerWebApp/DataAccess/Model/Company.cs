using System;

namespace DataAccess.Model
{

    public class Company
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public required string Address { get; set; }
        public required string City { get; set; }
        public required string State { get; set; }
        public required string ZipCode { get; set; }
        public required string Country { get; set; }
        public string Email { get; set; } = string.Empty;
        public int Phone { get; set; }
    }

}
