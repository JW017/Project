using System;

namespace DataAccess.Model
{
    public class InvoiceItem
    {

        public int invoiceNumber { get; set; } //foreign key to Invoice
        public string itemName { get; set; } = string.Empty;
        public Invoice Invoice { get; set; } = null!;

        public string description { get; set; } = string.Empty;

        public int qty { get; set; }

        public decimal unitPrice { get; set; }

        public decimal amount { get; set; }
    }

}
