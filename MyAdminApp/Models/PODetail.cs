using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyAdminApp.Models
{
    public class PODetail // Pastikan nama class sama persis dengan yang di DbContext
    {
        [Key]
        public int Id { get; set; }

        public string PONumber { get; set; }
        [ForeignKey("PONumber")]
        public PurchaseOrder? PurchaseOrder { get; set; }

        public string MaterialNumber { get; set; }
        [ForeignKey("MaterialNumber")]
        public Barang? Barang { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }
}