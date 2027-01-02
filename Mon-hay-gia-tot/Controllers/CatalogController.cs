using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.DTOs;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers;

public class CatalogController(ICatalogService catalogService) : Controller
{
    [HttpGet("/san-pham")]
    public async Task<IActionResult> Index(
        [FromQuery] CatalogFilterQueryModel queryModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ToastMessage"] = "Bộ lọc tìm kiếm không hợp lệ";
            queryModel = new CatalogFilterQueryModel();
        }

        return await RenderCatalogAsync(
            new BoLocSanPhamDto(
                KeHang: queryModel.Category,
                MucGia: queryModel.Budget,
                ChuDe: queryModel.Theme,
                GocRieng: queryModel.Collection,
                TuKhoa: queryModel.Q,
                SapXep: queryModel.Sort),
            cancellationToken);
    }

    [HttpGet("/danh-muc")]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
    {
        var categories = await catalogService.LayDanhSachKeHangAsync(cancellationToken);
        var model = categories.Select(c => c.ToViewModel()).ToList();

        ViewData["ActivePage"] = "category";
        return View(model);
    }

    [HttpGet("/danh-muc/{slug}")]
    public async Task<IActionResult> ByCategory(
        string slug,
        [FromQuery] string? sort,
        CancellationToken cancellationToken)
    {
        return await RenderCatalogAsync(new BoLocSanPhamDto(KeHang: slug, SapXep: sort), cancellationToken);
    }

    [HttpGet("/ngan-sach/{budget}")]
    public async Task<IActionResult> ByBudget(
        string budget,
        [FromQuery] string? sort,
        CancellationToken cancellationToken)
    {
        return await RenderCatalogAsync(new BoLocSanPhamDto(MucGia: budget, SapXep: sort), cancellationToken);
    }

    [HttpGet("/goc-nha/{theme}")]
    public async Task<IActionResult> ByTheme(
        string theme,
        [FromQuery] string? sort,
        CancellationToken cancellationToken)
    {
        return await RenderCatalogAsync(new BoLocSanPhamDto(ChuDe: theme, SapXep: sort), cancellationToken);
    }

    [HttpGet("/bo-suu-tap/{collection}")]
    public async Task<IActionResult> ByCollection(
        string collection,
        [FromQuery] string? sort,
        CancellationToken cancellationToken)
    {
        return await RenderCatalogAsync(new BoLocSanPhamDto(GocRieng: collection, SapXep: sort), cancellationToken);
    }

    [HttpGet("/san-pham/{slug}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken)
    {
        var detail = await catalogService.LayChiTietSanPhamAsync(slug, cancellationToken);
        if (detail is null)
            return NotFound();

        var model = new ProductDetailViewModel
        {
            Product = detail.SanPham.ToViewModel(),
            RelatedProducts = detail.SanPhamLienQuan.Select(p => p.ToViewModel()).ToList()
        };

        ViewData["ActivePage"] = "product";
        return View(model);
    }

    private async Task<IActionResult> RenderCatalogAsync(
        BoLocSanPhamDto boLoc,
        CancellationToken cancellationToken)
    {
        var result = await catalogService.TimSanPhamAsync(boLoc, cancellationToken);

        var model = new CatalogViewModel
        {
            Title = result.TieuDe,
            Products = result.SanPhams.Select(p => p.ToViewModel()).ToList(),
            Categories = result.KeHangs.Select(c => c.ToViewModel()).ToList(),
            ActiveCategory = result.KeHangDangChon,
            ActiveBudget = result.MucGiaDangChon,
            ActiveTheme = result.ChuDeDangChon,
            ActiveCollection = result.GocRiengDangChon,
            SearchQuery = result.TuKhoa,
            Sort = result.SapXep
        };

        ViewData["ActivePage"] = "shop";
        ViewData["SearchQuery"] = result.TuKhoa;
        return View("Index", model);
    }
}
