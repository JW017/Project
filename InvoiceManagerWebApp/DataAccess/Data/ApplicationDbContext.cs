using DataAccess.Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Data
{

    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {}

        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }

    }

}