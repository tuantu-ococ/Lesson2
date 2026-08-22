using Microsoft.AspNetCore.Mvc;

namespace Lesson_2.Models
{
    public class Product : Controller
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string CreatedAt { get; set; }
        public string ImageUrl { get; set; }
    }
}
