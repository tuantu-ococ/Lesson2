using Microsoft.AspNetCore.Mvc;
using Lesson_2.Models;
using System.Collections.Generic;

namespace Lesson_2.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", Price = 500000, CreatedAt = "25-12-2020", ImageUrl = "~/Images/OIP.webp" },
                new Product { Id = 2, Name = "Product 2", Price = 700000, CreatedAt = "25-12-2020", ImageUrl = "~/Images/OIP (1).webp" },
                new Product { Id = 3, Name = "Product 3", Price = 550000, CreatedAt = "25-12-2020", ImageUrl = "~/Images/OIP (2).webp" },
                new Product { Id = 4, Name = "Product 4", Price = 550000, CreatedAt = "25-12-2020", ImageUrl = "~/Images/OIP (3).webp" }
            };

            return View(products);
        }
    }
}
