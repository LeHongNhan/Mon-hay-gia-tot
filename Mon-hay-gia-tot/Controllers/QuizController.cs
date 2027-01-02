using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers;

public class QuizController(IQuizService quizService) : Controller
{
    [HttpGet("/trac-nghiem")]
    public async Task<IActionResult> Index(
        [FromQuery] QuizQueryModel query,
        CancellationToken cancellationToken)
    {
        var isValid = ModelState.IsValid;
        var theme = isValid ? query.Theme : null;
        var maxPrice = isValid ? query.MaxPrice : null;

        var result = await quizService.LayTrangTracNghiemAsync(theme, maxPrice, cancellationToken);

        var model = new QuizViewModel
        {
            Themes = result.ChuDes.Select(t => t.ToViewModel()).ToList(),
            Budgets = result.MucGias.Select(m => m.ToViewModel()).ToList(),
            SelectedTheme = result.ChuDeDangChon,
            SelectedMaxPrice = result.GiaToiDaDangChon,
            HasSubmitted = isValid && result.DaGui,
            Results = result.KetQuas.Select(p => p.ToViewModel()).ToList()
        };

        ViewData["ActivePage"] = "quiz";
        return View(model);
    }
}
