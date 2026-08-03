using System;

namespace DataAccess.Model
{

    public class Invoice
    {
        public int invoiceNumber { get; set; }
        public int companyId { get; set; }
        public DateTime invoiceDate { get; set; }
        public ICollection<InvoiceItem> invoiceItems { get; set; } = new List<InvoiceItem>();
    }

}