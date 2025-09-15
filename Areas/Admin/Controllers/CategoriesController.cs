using e_commerce.Data;
using e_commerce.Models;
using Microsoft.AspNetCore.Mvc;

namespace e_commerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var categories = context.Categories.ToList();
            return View(categories);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category request)
        {
             if(ModelState.IsValid)
             {
                context.Categories.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
             }
            return View();
        }
        public IActionResult Delete(int id)
        {
            var category = context.Categories.FirstOrDefault(c => c.id == id);
            if(category is not null)
            {
                context.Categories.Remove(category);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");

        }
    }
}
