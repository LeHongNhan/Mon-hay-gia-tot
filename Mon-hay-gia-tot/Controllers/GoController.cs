using Microsoft.AspNetCore.Mvc;

namespace Mon_hay_gia_tot.Controllers
{
    public class GoController : Controller
    {
        [HttpGet("/go/{slug}")]
        public IActionResult Index(string slug)
        {
            var product = CatalogController.SampleProducts
                .FirstOrDefault(p => p.Id.Equals(slug, StringComparison.OrdinalIgnoreCase));

            if (product is null || string.IsNullOrWhiteSpace(product.ShopeeUrl))
            {
                return NotFound();
            }

            return Redirect(product.ShopeeUrl);
        }
    }
}
