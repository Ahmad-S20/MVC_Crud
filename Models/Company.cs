using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace e_commerce.Models
{
    public class Company
    {
        public int Id { get; set; }
        [DisplayName("company name")]
        [MinLength(5)]
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Product> Products { get; set; }

    }
}
