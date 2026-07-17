using System;

namespace DataAccess.Model
{
    public class InvoiceItem
    {
        public string InvoiceItemName { get; set; } = string.Empty;

        public int InvoiceId { get; set; } //foreign key to Invoice

        public Invoice Invoice { get; set; } = null!;

        public string Description { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Amount { get; set; }
    }

}
