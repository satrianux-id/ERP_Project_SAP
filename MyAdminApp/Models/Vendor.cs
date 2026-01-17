using System.ComponentModel.DataAnnotations;

namespace MyAdminApp.Models
{
    public class Vendor
    {
        [Key]
        [Display(Name = "Vendor Code")]
        public string VendorCode { get; set; } // Contoh: V-1001

        [Required]
        [Display(Name = "Vendor Name")]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}