using System.ComponentModel.DataAnnotations;

namespace MyFirstMVCApp.Models
{
    public class Product
    {
        [Key] // Defines this as the Primary Key for the Database
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 10000.00, ErrorMessage = "Price must be between 0.01 and 10,000")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "Date Registered")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Please select a category")]
        public string Category { get; set; } = string.Empty;
    }
}