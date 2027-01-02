using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers;

public class HomeController(
    ICatalogService catalogService,
    ISiteContentService siteContentService,
    IContactService contactService) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var data = await catalogService.LayDuLieuTrangChuAsync(cancellationToken);

        var model = new HomeViewModel
        {
            Categories = data.KeHangs.Select(c => c.ToViewModel()).ToList(),
            Budgets = data.MucGias.Select(m => m.ToViewModel()).ToList(),
            Themes = data.ChuDes.Select(t => t.ToViewModel()).ToList(),
            Collections = data.GocRiengs.Select(g => g.ToViewModel()).ToList(),
            FeaturedProducts = data.SanPhamNoiBats.Select(p => p.ToViewModel()).ToList()
        };

        ViewData["ActivePage"] = "home";
        return View(model);
    }

    [HttpGet("/gioi-thieu")]
    public async Task<IActionResult> About(CancellationToken cancellationToken)
    {
        var model = await BuildAboutViewModelAsync(new ContactFormModel(), cancellationToken);
        ViewData["ActivePage"] = "about";
        return View(model);
    }

    [HttpPost("/lien-he")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(
        [Bind(Prefix = "ContactForm")] ContactFormModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var invalidModel = await BuildAboutViewModelAsync(form, cancellationToken);
            ViewData["ActivePage"] = "about";
            TempData["ToastMessage"] = "Vui lòng kiểm tra lại thông tin gửi lời nhắn";
            return View("About", invalidModel);
        }

        await contactService.LuuLoiNhanAsync(
            new LoiNhanMoiDto(form.Name, form.Email, form.Message),
            cancellationToken);

        TempData["ToastMessage"] = "Đã gửi lời nhắn tới tiệm";
        return Redirect("/gioi-thieu#lien-he");
    }

    private async Task<AboutViewModel> BuildAboutViewModelAsync(
        ContactFormModel form,
        CancellationToken cancellationToken)
    {
        var content = await siteContentService.LayNoiDungGioiThieuAsync(cancellationToken);
        return new AboutViewModel
        {
            Email = content.EmailLienHe,
            ResponseHours = content.GioPhanHoi,
            Address = content.DiaChi,
            Description = content.MoTaGioiThieu,
            ContactForm = form
        };
    }
}
