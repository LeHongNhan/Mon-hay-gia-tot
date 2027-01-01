using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Categories = CatalogController.SampleCategories,
                FeaturedProducts = CatalogController.SampleProducts.Take(4).ToList()
            };

            ViewData["ActivePage"] = "home";
            return View(model);
        }

        [HttpGet("/gioi-thieu")]
        public IActionResult About()
        {
            ViewData["ActivePage"] = "about";
            return View();
        }

        [HttpPost("/lien-he")]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactFormModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name) ||
                string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Message))
            {
                TempData["ToastMessage"] = "Vui lòng điền đầy đủ thông tin trước khi gửi";
                return Redirect("/gioi-thieu#lien-he");
            }

            TempData["ToastMessage"] = "Đã gửi lời nhắn tới tiệm";
            return Redirect("/gioi-thieu#lien-he");
        }
    }
}
