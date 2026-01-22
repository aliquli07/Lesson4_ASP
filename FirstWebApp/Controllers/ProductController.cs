using Microsoft.AspNetCore.Mvc;
using FirstWebApp.Models;
using RandomFriendlyNameGenerator; // Istedim Random Ad yaratdirim bacarmadim
using System.Linq;

namespace FirstWebApp.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products;
        

        public ProductController()
        {
            if (products == null)
            {
                products = new List<Product>();
                for (int i = 1; i <= 30; i++)
                {
                    products.Add(new Product
                    {
                        Id = i,
                        Name = $"Product :{i}",
                        Price = i * 10
                    });
                }
            }
        }

        public IActionResult GetAllProduct()
        {
            return View(products);
        }

        public IActionResult GetProductById(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            return View("Detail", product);
        }

        public IActionResult DeleteProductById(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product != null)
                products.Remove(product);

            return RedirectToAction("GetAllProduct");
        }
    }
}
