using System.ComponentModel.DataAnnotations;

namespace MyAdminApp.Models
{
    public class Barang
    {
        [Key]
        public string MaterialNumber { get; set; }
        public string Description { get; set; }
        public string MaterialGroup { get; set; }
        public string UoM { get; set; }

        // Cukup tulis satu kali saja:
        public decimal Stock { get; set; } = 0;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}