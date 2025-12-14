using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebSecurityLand.Alice.Models;

namespace WebSecurityLand.Alice.Controllers
{

    public class HomeController : Controller
    {
        [HttpGet("/login")]
        public IActionResult Login() => View();

        [HttpGet("/")]
        public IActionResult Index(string? search)
        {
            var allItems = GetSampleShopItems();

            var filteredItems = string.IsNullOrWhiteSpace(search)
                ? allItems
                : allItems.Where(item =>
                    item.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    item.Category.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();

            var viewModel = new ShopViewModel
            {
                Items = filteredItems,
                SearchQuery = search,
                Categories = allItems.Select(i => i.Category).Distinct().ToList()
            };

            return View(viewModel);
        }

        private List<ShopItem> GetSampleShopItems()
        {
            return new List<ShopItem>
            {
                new ShopItem { Id = 1, Name = "Wireless Headphones", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 79.99m, Category = "Electronics" },
                new ShopItem { Id = 2, Name = "Smart Watch", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 199.99m, Category = "Electronics" },
                new ShopItem { Id = 3, Name = "Bluetooth Speaker", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 49.99m, Category = "Electronics" },
                new ShopItem { Id = 4, Name = "USB-C Cable", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 12.99m, Category = "Electronics" },
                new ShopItem { Id = 5, Name = "Cotton T-Shirt", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 24.99m, Category = "Fashion" },
                new ShopItem { Id = 6, Name = "Denim Jeans", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 59.99m, Category = "Fashion" },
                new ShopItem { Id = 7, Name = "Running Shoes", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 89.99m, Category = "Fashion" },
                new ShopItem { Id = 8, Name = "Winter Jacket", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 129.99m, Category = "Fashion" },
                new ShopItem { Id = 9, Name = "Coffee Maker", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 69.99m, Category = "Home & Garden" },
                new ShopItem { Id = 10, Name = "Plant Pot Set", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 34.99m, Category = "Home & Garden" },
                new ShopItem { Id = 11, Name = "Desk Lamp", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 44.99m, Category = "Home & Garden" },
                new ShopItem { Id = 12, Name = "Throw Blanket", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 39.99m, Category = "Home & Garden" },
                new ShopItem { Id = 13, Name = "Programming 101", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 29.99m, Category = "Books" },
                new ShopItem { Id = 14, Name = "Mystery Novel", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 14.99m, Category = "Books" },
                new ShopItem { Id = 15, Name = "Cookbook Collection", ImageUrl = "/images/picture.jpg", DetailUrl = "#", Price = 39.99m, Category = "Books" }
            };
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
