using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace e_commerce.Models
{
    public class Product
    {
        public int Id { set; get; }
        [Required]
        [MinLength(3)]
        [MaxLength(100)]

        public string Name { set; get; }
        public string Description { set; get; }
        [Range(0,10000)]
        public decimal Price { set; get; }
        [Range(0, 5)]
        public double Rate { set; get; }
        [Range(0, 500)]
        public int Quantity { set; get; }
        public double Discount { set; get; }
        public string Image { set; get; }

        public int CategoryId { set; get; }
        [ValidateNever]
        public Category category { set; get; }

        // new for company

        public int CompanyId { set; get; }

        [ValidateNever]
        public Company company { set; get; }
    }
}
