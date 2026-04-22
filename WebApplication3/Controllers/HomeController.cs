using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication3.Controllers
{
    // Model qovluğuna toxunmadan müvəqqəti data klassı
    public class ProductData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
    }

    public class HomeController : Controller
    {
        // Məlumatların silinməməsi üçün mütləq static olmalıdır
        private static List<ProductData> _inventory = new List<ProductData>
        {
            new ProductData { Id = 1, Name = "Düyü", Quantity = 2 }
        };

        public IActionResult Index()
        {
            return View(_inventory);
        }

        [HttpPost]
        public IActionResult AddProduct(string productName, int quantity)
        {
            int nextId = _inventory.Any() ? _inventory.Max(p => p.Id) + 1 : 1;
            _inventory.Add(new ProductData
            {
                Id = nextId,
                Name = productName,
                Quantity = quantity
            });
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SellProduct(int id)
        {
            var item = _inventory.FirstOrDefault(x => x.Id == id);
            if (item != null && item.Quantity > 0) item.Quantity--;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var item = _inventory.FirstOrDefault(x => x.Id == id);
            if (item != null) _inventory.Remove(item);
            return RedirectToAction("Index");
        }
    }
}
