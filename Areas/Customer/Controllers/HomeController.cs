using e_commerce.Data;
using Microsoft.AspNetCore.Mvc;

namespace e_commerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            ViewBag.cetegories = context.Categories.ToList();
            // or ViewData["cetegories"] =  context.Categories.ToList();
            ViewBag.products = context.products.ToList();
            return View();
        }
    }
}
