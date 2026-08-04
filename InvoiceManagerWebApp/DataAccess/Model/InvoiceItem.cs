using System;

namespace DataAccess.Model
{
    public class InvoiceItem
    {
        public int invoiceItemId { get; set; }
        public int invoiceId{ get; set; }
        public string itemName { get; set; } = string.Empty;
        public Invoice Invoice { get; set; } = null!;

        public string description { get; set; } = string.Empty;

        public int qty { get; set; }

        public decimal unitPrice { get; set; }

        public decimal amount { get; set; }
    }

}
