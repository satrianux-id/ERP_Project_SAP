using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Tambahkan ini

namespace MyAdminApp.Models
{
    public class PurchaseOrder
    {
        [Key]
        public string PONumber { get; set; }

        [Required]
        public string VendorCode { get; set; }

        [ForeignKey("VendorCode")]
        public Vendor? Vendor { get; set; }

        public DateTime PODate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")] // Mencegah warning presisi
        public decimal TotalAmount { get; set; }

        public List<PODetail> Items { get; set; } = new List<PODetail>();

        public int Status { get; set; } = 0;
    }
}