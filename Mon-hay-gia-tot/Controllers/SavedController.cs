using Microsoft.AspNetCore.Mvc;

namespace Mon_hay_gia_tot.Controllers
{
    public class SavedController : Controller
    {
        [HttpGet("/mon-da-luu")]
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "saved";
            return View(CatalogController.SampleProducts);
        }
    }
}
