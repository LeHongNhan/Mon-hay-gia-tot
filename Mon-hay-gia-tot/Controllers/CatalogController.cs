using Microsoft.AspNetCore.Mvc;
using Mon_hay_gia_tot.Models;

namespace Mon_hay_gia_tot.Controllers
{
    public class CatalogController : Controller
    {
        public static readonly IReadOnlyList<ProductViewModel> SampleProducts =
        [
            new ProductViewModel
            {
                Id = "quat-mini",
                Name = "Quạt mini để bàn nhỏ gọn",
                Price = 89000,
                Category = "gia-dung",
                CategoryLabel = "Gia dụng",
                Highlight = "Đáng chú ý",
                BadgeTone = "bg-[#4c8c4a] text-white",
                Budget = "200k",
                Theme = "goc-lam-viec",
                Collection = "yeu-thich",
                Note = "Gió mát êm, mang đi đâu cũng tiện",
                Image = "/assets/images/prod-fan.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=quat+mini+de+ban",
                Detail = "Quạt chạy êm với 3 mức gió nhẹ, dùng pin sạc USB-C nên để bàn học hay mang theo người đều gọn."
            },
            new ProductViewModel
            {
                Id = "noi-chien-mini",
                Name = "Nồi chiên không dầu mini",
                Price = 699000,
                Category = "do-bep",
                CategoryLabel = "Đồ bếp",
                Highlight = "",
                BadgeTone = "",
                Budget = "500k",
                Theme = "phong-tro",
                Collection = "yeu-thich",
                Note = "Nấu nhanh cho 1 đến 2 người",
                Image = "/assets/images/prod-airfryer.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=noi+chien+khong+dau+mini",
                Detail = "Kích thước vừa vặn cho gian bếp nhỏ, lòng nồi chống dính dễ rửa, nướng khoai hay làm đồ ăn vặt rất nhanh."
            },
            new ProductViewModel
            {
                Id = "den-ngu-meo",
                Name = "Đèn ngủ mèo ánh sáng dịu",
                Price = 129000,
                Category = "nha-cua",
                CategoryLabel = "Nhà cửa",
                Highlight = "",
                BadgeTone = "bg-[#4c8c4a] text-white",
                Budget = "200k",
                Theme = "mon-doc-dao",
                Collection = "mon-la",
                Note = "Ánh vàng ấm, nhìn là thấy thư giãn",
                Image = "/assets/images/prod-catlamp.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=den+ngu+meo+silicone",
                Detail = "Thân đèn silicone mềm mịn, chạm nhẹ để đổi độ sáng, để đầu giường ngủ hay bàn học đều ấm mắt."
            },
            new ProductViewModel
            {
                Id = "tai-nghe-mini",
                Name = "Tai nghe Bluetooth mini",
                Price = 249000,
                Category = "cong-nghe",
                CategoryLabel = "Công nghệ",
                Highlight = "",
                BadgeTone = "",
                Budget = "500k",
                Theme = "goc-lam-viec",
                Collection = "moi-len-ke",
                Note = "Bỏ túi gọn nhẹ, nghe ổn định",
                Image = "/assets/images/cat-buds.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=tai+nghe+bluetooth+mini",
                Detail = "Hộp sạc nhỏ xíu bỏ vừa túi quần, kết nối nhanh, nghe nhạc hay học online hằng ngày đều ổn."
            },
            new ProductViewModel
            {
                Id = "den-tho-nho",
                Name = "Đèn thỏ mini để bàn",
                Price = 49000,
                Category = "do-choi",
                CategoryLabel = "Đồ chơi",
                Highlight = "Dưới 50K",
                BadgeTone = "bg-[#e66f22] text-white",
                Budget = "50k",
                Theme = "qua-tang",
                Collection = "mon-la",
                Note = "Nhỏ nhắn, dễ thương hết nấc",
                Image = "/assets/images/prod-bunny.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=den+ngu+con+tho+mini",
                Detail = "Món nhỏ trang trí bàn học hoặc làm quà tặng bạn bè vừa xinh vừa nhẹ túi tiền."
            },
            new ProductViewModel
            {
                Id = "ly-giu-nhiet",
                Name = "Ly giữ nhiệt xanh mint",
                Price = 95000,
                Category = "gia-dung",
                CategoryLabel = "Gia dụng",
                Highlight = "Dưới 100K",
                BadgeTone = "bg-[#4c8c4a] text-white",
                Budget = "100k",
                Theme = "goc-lam-viec",
                Collection = "yeu-thich",
                Note = "Giữ lạnh lâu, màu dịu mắt",
                Image = "/assets/images/prod-tumbler.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=ly+giu+nhiet+xanh+mint",
                Detail = "Ruột inox giữ nóng lạnh nhiều tiếng, nắp kín mang đi làm hay đi học không lo đổ nước."
            },
            new ProductViewModel
            {
                Id = "tai-nghe-chup",
                Name = "Tai nghe chụp tai không dây",
                Price = 389000,
                Category = "cong-nghe",
                CategoryLabel = "Công nghệ",
                Highlight = "Đáng thử",
                BadgeTone = "bg-[#7c5cbf] text-white",
                Budget = "500k",
                Theme = "goc-lam-viec",
                Collection = "yeu-thich",
                Note = "Đệm tai mềm, đeo lâu không mỏi",
                Image = "/assets/images/prod-headphones.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=tai+nghe+chup+tai+bluetooth",
                Detail = "Tông kem nhã nhặn, đệm tai êm ái, hợp lúc cần tập trung làm việc hoặc thư giãn cuối tuần."
            },
            new ProductViewModel
            {
                Id = "noi-xanh-pastel",
                Name = "Nồi nấu mì nắp kính xanh pastel",
                Price = 179000,
                Category = "do-bep",
                CategoryLabel = "Đồ bếp",
                Highlight = "Bếp xinh",
                BadgeTone = "bg-[#4c8c4a] text-white",
                Budget = "200k",
                Theme = "phong-tro",
                Collection = "moi-len-ke",
                Note = "Nấu ăn gọn lẹ cho phòng trọ",
                Image = "/assets/images/cat-pot.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=noi+nau+mi+xanh+pastel",
                Detail = "Kiểu dáng bo tròn xinh xắn, tay cầm cách nhiệt, nấu canh hay nấu mì cho 1 đến 2 người rất tiện."
            },
            new ProductViewModel
            {
                Id = "chao-chong-dinh",
                Name = "Chảo chiên chống dính lòng sâu",
                Price = 159000,
                Category = "do-bep",
                CategoryLabel = "Đồ bếp",
                Highlight = "",
                BadgeTone = "",
                Budget = "200k",
                Theme = "phong-tro",
                Collection = "moi-len-ke",
                Note = "Chiên xào ít dầu, dễ chùi rửa",
                Image = "/assets/images/cat-pan.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=chao+chong+dinh+mini",
                Detail = "Lòng chảo chống dính dùng được cả bếp từ lẫn bếp gas, kích thước vừa tay cho căn bếp nhỏ."
            },
            new ProductViewModel
            {
                Id = "gau-bong-no",
                Name = "Gấu bông nơ nâu mềm mịn",
                Price = 145000,
                Category = "do-choi",
                CategoryLabel = "Đồ chơi",
                Highlight = "Quà xinh",
                BadgeTone = "bg-[#e66f22] text-white",
                Budget = "200k",
                Theme = "qua-tang",
                Collection = "yeu-thich",
                Note = "Ôm êm tay, tặng ai cũng thích",
                Image = "/assets/images/cat-bear.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=gau+bong+nho+de+thuong",
                Detail = "Chất lông mịn màng kèm chiếc nơ nâu ấm áp, hợp làm quà sinh nhật hoặc để góc giường cho thêm ấm."
            },
            new ProductViewModel
            {
                Id = "mo-hinh-nha-go",
                Name = "Mô hình nhà gỗ mini",
                Price = 85000,
                Category = "nha-cua",
                CategoryLabel = "Nhà cửa",
                Highlight = "Món lạ",
                BadgeTone = "bg-[#4c8c4a] text-white",
                Budget = "100k",
                Theme = "phong-tro",
                Collection = "mon-la",
                Note = "Nhỏ xinh, đặt kệ sách rất hợp",
                Image = "/assets/images/cat-home.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=mo+hinh+nha+go+mini+decor",
                Detail = "Ngôi nhà gỗ kèm tán cây xanh nhỏ, đặt trên bàn làm việc nhìn là thấy dịu mắt liền."
            },
            new ProductViewModel
            {
                Id = "bap-rang-bo",
                Name = "Bắp rang bơ vị caramel hộp lớn",
                Price = 45000,
                Category = "an-vat",
                CategoryLabel = "Ăn vặt",
                Highlight = "Dưới 50K",
                BadgeTone = "bg-[#e66f22] text-white",
                Budget = "50k",
                Theme = "qua-tang",
                Collection = "moi-len-ke",
                Note = "Giòn rụm, thơm mùi bơ sữa",
                Image = "/assets/images/cat-snack.png",
                ShopeeUrl = "https://shopee.vn/search?keyword=bap+rang+bo+caramel",
                Detail = "Hạt bắp nổ đều phủ lớp caramel ngọt vừa, hợp để nhâm nhi lúc xem phim cuối tuần."
            }
        ];

        public static readonly IReadOnlyList<CategoryViewModel> SampleCategories =
        [
            new CategoryViewModel { Slug = "an-vat", Name = "Ăn Vặt", Image = "/assets/images/cat-snack.png", TileClass = "cat-tile-snack", ProductCount = 1 },
            new CategoryViewModel { Slug = "gia-dung", Name = "Gia Dụng", Image = "/assets/images/cat-pot.png", TileClass = "cat-tile-appliances", ProductCount = 2 },
            new CategoryViewModel { Slug = "do-choi", Name = "Đồ Chơi", Image = "/assets/images/cat-bear.png", TileClass = "cat-tile-toys", ProductCount = 2 },
            new CategoryViewModel { Slug = "do-bep", Name = "Đồ Bếp", Image = "/assets/images/cat-pan.png", TileClass = "cat-tile-kitchen", ProductCount = 3 },
            new CategoryViewModel { Slug = "nha-cua", Name = "Nhà Cửa", Image = "/assets/images/cat-home.png", TileClass = "cat-tile-home", ProductCount = 2 },
            new CategoryViewModel { Slug = "cong-nghe", Name = "Công Nghệ", Image = "/assets/images/cat-buds.png", TileClass = "cat-tile-tech", ProductCount = 2 }
        ];

        private static readonly Dictionary<string, string> FilterTitles = new(StringComparer.OrdinalIgnoreCase)
        {
            ["50k"] = "Kệ dưới 50K",
            ["100k"] = "Kệ dưới 100K",
            ["200k"] = "Kệ dưới 200K",
            ["500k"] = "Kệ dưới 500K",
            ["goc-lam-viec"] = "Góc làm việc dễ chịu",
            ["phong-tro"] = "Phòng trọ có gu",
            ["mon-doc-dao"] = "Món gì mà hay vậy?",
            ["qua-tang"] = "Quà tặng dưới 200K",
            ["mon-la"] = "Món lạ trong tiệm",
            ["yeu-thich"] = "Khách ghé tiệm thích",
            ["moi-len-ke"] = "Mới lên kệ"
        };

        [HttpGet("/san-pham")]
        public IActionResult Index(
            string? category = null,
            string? budget = null,
            string? theme = null,
            string? collection = null,
            string? q = null,
            string? sort = null)
        {
            return RenderCatalog(category, budget, theme, collection, q, sort);
        }

        [HttpGet("/danh-muc")]
        public IActionResult Categories()
        {
            var categories = SampleCategories.Select(c => new CategoryViewModel
            {
                Slug = c.Slug,
                Name = c.Name,
                Image = c.Image,
                TileClass = c.TileClass,
                ProductCount = SampleProducts.Count(p => p.Category.Equals(c.Slug, StringComparison.OrdinalIgnoreCase))
            }).ToList();

            ViewData["ActivePage"] = "category";
            return View(categories);
        }

        [HttpGet("/danh-muc/{slug}")]
        public IActionResult ByCategory(string slug, string? sort = null)
        {
            return RenderCatalog(category: slug, sort: sort);
        }

        [HttpGet("/ngan-sach/{budget}")]
        public IActionResult ByBudget(string budget, string? sort = null)
        {
            return RenderCatalog(budget: budget, sort: sort);
        }

        [HttpGet("/goc-nha/{theme}")]
        public IActionResult ByTheme(string theme, string? sort = null)
        {
            return RenderCatalog(theme: theme, sort: sort);
        }

        [HttpGet("/bo-suu-tap/{collection}")]
        public IActionResult ByCollection(string collection, string? sort = null)
        {
            return RenderCatalog(collection: collection, sort: sort);
        }

        [HttpGet("/san-pham/{slug}")]
        public IActionResult Detail(string slug)
        {
            var product = SampleProducts.FirstOrDefault(p => p.Id.Equals(slug, StringComparison.OrdinalIgnoreCase));
            if (product is null)
            {
                return NotFound();
            }

            var model = new ProductDetailViewModel
            {
                Product = product,
                RelatedProducts = SampleProducts.Where(p => p.Id != product.Id).Take(4).ToList()
            };

            ViewData["ActivePage"] = "product";
            return View(model);
        }

        private IActionResult RenderCatalog(
            string? category = null,
            string? budget = null,
            string? theme = null,
            string? collection = null,
            string? q = null,
            string? sort = null)
        {
            var activeCategory = string.IsNullOrWhiteSpace(category) ? "all" : category.Trim();
            var activeBudget = budget?.Trim() ?? string.Empty;
            var activeTheme = theme?.Trim() ?? string.Empty;
            var activeCollection = collection?.Trim() ?? string.Empty;
            var query = q?.Trim() ?? string.Empty;
            var activeSort = string.IsNullOrWhiteSpace(sort) ? "default" : sort.Trim().ToLowerInvariant();

            IEnumerable<ProductViewModel> filtered = SampleProducts;

            if (!activeCategory.Equals("all", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(p => p.Category.Equals(activeCategory, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(activeBudget))
                filtered = filtered.Where(p => p.Budget.Equals(activeBudget, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(activeTheme))
                filtered = filtered.Where(p => p.Theme.Equals(activeTheme, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(activeCollection))
                filtered = filtered.Where(p => p.Collection.Equals(activeCollection, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(query))
                filtered = filtered.Where(p =>
                    p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.Note.Contains(query, StringComparison.OrdinalIgnoreCase));

            filtered = activeSort switch
            {
                "asc" => filtered.OrderBy(p => p.Price),
                "desc" => filtered.OrderByDescending(p => p.Price),
                _ => filtered
            };

            string title;
            if (!string.IsNullOrEmpty(query))
                title = $"Kết quả cho \"{query}\"";
            else if (FilterTitles.TryGetValue(activeBudget, out var budgetTitle))
                title = budgetTitle;
            else if (FilterTitles.TryGetValue(activeTheme, out var themeTitle))
                title = themeTitle;
            else if (FilterTitles.TryGetValue(activeCollection, out var colTitle))
                title = colTitle;
            else
                title = SampleCategories.FirstOrDefault(c => c.Slug.Equals(activeCategory, StringComparison.OrdinalIgnoreCase))?.Name
                        ?? "Tất cả món hay trong tiệm";

            var model = new CatalogViewModel
            {
                Title = title,
                Products = filtered.ToList(),
                Categories = SampleCategories,
                ActiveCategory = activeCategory,
                ActiveBudget = activeBudget,
                ActiveTheme = activeTheme,
                ActiveCollection = activeCollection,
                SearchQuery = query,
                Sort = activeSort
            };

            ViewData["ActivePage"] = "shop";
            ViewData["SearchQuery"] = query;
            return View("Index", model);
        }
    }
}
