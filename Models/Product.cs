using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductRoleApp.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.0, 1_000_000.0, ErrorMessage = "Price must be between 0 and 1,000,000")]
        [Display(Name = "Price ($)")]
        public decimal? Price { get; set; }
    }
}
