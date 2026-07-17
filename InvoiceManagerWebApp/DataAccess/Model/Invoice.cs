using System;

namespace DataAccess.Model
{

    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int CompanyId { get; set; }
        public required string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
    }

}