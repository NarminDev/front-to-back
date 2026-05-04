using front_to_back.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace front_to_back.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", ImageUrl = "blog-post-04.jpg", Category = "Category 1" },
                new Product { Id = 2, Name = "Product 2", ImageUrl = "blog-post-02.jpg", Category = "Category 2" },
                new Product { Id = 3, Name = "Product 3", ImageUrl = "blog-post-03.jpg", Category = "Category 1" },
                new Product { Id = 4, Name = "Product 4", ImageUrl = "blog-post-04.jpg", Category = "Category 2" },
                new Product { Id = 5, Name = "Product 5", ImageUrl = "blog-post-03.jpg", Category = "Category 1" },
            };
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
