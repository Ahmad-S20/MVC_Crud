using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace e_commerce.Models
{
    public class Category
    {
        public int id { set; get; }
        public string name { set; get; }
        [ValidateNever] // to avoid validating it in the model state
        public List<Product> Products { set; get; }
    }
}
