using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Application.Interfaces;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers;

public class PostsController(IPostService postService) : Controller
{
    [HttpGet("/bai-viet")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var posts = await postService.LayDanhSachBaiVietDaDangAsync(cancellationToken);
        var model = posts.Select(p => p.ToViewModel()).ToList();

        ViewData["ActivePage"] = "posts";
        return View(model);
    }
}
