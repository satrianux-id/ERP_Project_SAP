using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyAdminApp.Models;

namespace MyAdminApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        //public DbSet<MyAdminApp.Models.Barang> Barang { get; set; } = default!;
        public DbSet<MyAdminApp.Models.Vendor> Vendor { get; set; } = default!;
        public DbSet<PurchaseOrder> PurchaseOrder { get; set; }
        public DbSet<PODetail> PODetail { get; set; }

        public DbSet<Barang> Barang { get; set; }
        public DbSet<StockLog> StockLog { get; set; }

    }  
}


