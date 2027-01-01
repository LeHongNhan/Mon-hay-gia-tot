using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers
{
    public class PostsController : Controller
    {
        public static readonly IReadOnlyList<PostViewModel> SamplePosts =
        [
            new PostViewModel
            {
                Slug = "goc-lam-viec-de-chiu",
                Tag = "Góc làm việc",
                Title = "5 món nhỏ dưới 200K giúp bàn làm việc gọn gàng hơn",
                Excerpt = "Thêm một chiếc quạt mini êm ái với ly giữ nhiệt là góc ngồi làm việc đã dễ chịu hơn hẳn.",
                Image = "/assets/images/theme-desk.png"
            },
            new PostViewModel
            {
                Slug = "phong-tro-co-gu",
                Tag = "Phòng trọ có gu",
                Title = "Chọn đồ bếp và đồ trang trí cho phòng nhỏ vẫn thoáng đẹp",
                Excerpt = "Ưu tiên đồ vừa tay, tông màu gỗ và xanh dịu để căn phòng nhìn lúc nào cũng gọn gàng.",
                Image = "/assets/images/theme-room.png"
            },
            new PostViewModel
            {
                Slug = "qua-tang-duoi-200k",
                Tag = "Quà tặng",
                Title = "Vài gợi ý quà dưới 200K vừa xinh vừa dùng được mỗi ngày",
                Excerpt = "Từ đèn ngủ mèo phát sáng dịu nhẹ đến gấu bông nơ nâu, món nào cũng dễ tặng.",
                Image = "/assets/images/theme-gift.png"
            }
        ];

        [HttpGet("/bai-viet")]
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "posts";
            return View(SamplePosts);
        }
    }
}
