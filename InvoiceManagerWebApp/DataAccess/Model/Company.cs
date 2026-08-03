using System;

namespace DataAccess.Model
{

    public class Company
    {
        public int companyId { get; set; }
        public required string companyName { get; set; }
        public required string address1 { get; set; }
        public required string address2 { get; set; }
        public required string address3 { get; set; }
        public string companyTel { get; set; } = string.Empty;
        public string companyEmail { get; set; } = string.Empty;
    }

}
