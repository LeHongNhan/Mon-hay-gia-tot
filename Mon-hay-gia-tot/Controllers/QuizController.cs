using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers
{
    public class QuizController : Controller
    {
        [HttpGet("/trac-nghiem")]
        public IActionResult Index(string? theme = null, int? maxPrice = null)
        {
            var hasSubmitted = !string.IsNullOrWhiteSpace(theme) && maxPrice.HasValue;
            var selectedTheme = string.IsNullOrWhiteSpace(theme) ? "goc-lam-viec" : theme.Trim();
            var selectedMaxPrice = maxPrice ?? 200000;

            IReadOnlyList<ProductViewModel> results = [];
            if (hasSubmitted)
            {
                var matches = CatalogController.SampleProducts
                    .Where(p => p.Theme.Equals(selectedTheme, StringComparison.OrdinalIgnoreCase) && p.Price <= selectedMaxPrice)
                    .ToList();

                if (matches.Count == 0)
                {
                    matches = CatalogController.SampleProducts
                        .Where(p => p.Price <= selectedMaxPrice)
                        .Take(2)
                        .ToList();
                }

                results = matches;
            }

            var model = new QuizViewModel
            {
                SelectedTheme = selectedTheme,
                SelectedMaxPrice = selectedMaxPrice,
                HasSubmitted = hasSubmitted,
                Results = results
            };

            ViewData["ActivePage"] = "quiz";
            return View(model);
        }
    }
}
