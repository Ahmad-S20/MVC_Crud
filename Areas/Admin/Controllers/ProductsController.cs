using e_commerce.Data;
using e_commerce.Models;
using e_commerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace e_commerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var products = context.products.ToList();
            return View(products);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = context.Categories.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product request,IFormFile image)
        {
            if(!ModelState.IsValid)
            {
                ViewBag.Categories = context.Categories.ToList();
                return View(request);
            }
            var imageService = new ImageService();
            string fileName = imageService.UploadImage(image);
            request.Image = fileName;
            context.products.Add(request);
            context.SaveChanges();
            return RedirectToAction("Index");
           // if()

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = context.products.Find(id);
            ViewBag.Categories = context.Categories.ToList();
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product request,IFormFile? img)
        {
            var existing_img = context.products.AsNoTracking().FirstOrDefault(p => p.Id == request.Id).Image;
            if (img is not null)
            {
                var imageService = new ImageService();
                string fileName = imageService.UploadImage(img);
                request.Image = fileName;
                imageService.DeleteImage(existing_img);
            }
            else
            {
                request.Image = existing_img;
            }
            context.products.Update(request);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var product = context.products.FirstOrDefault(p => p.Id == id);
            var fullPath = Path.Combine(Directory.GetCurrentDirectory() + @"\wwwroot\images", product.Image);
            System.IO.File.Delete(fullPath);
            context.products.Remove(product);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
