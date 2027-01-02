using System.ComponentModel.DataAnnotations;

namespace Mon_hay_gia_tot.Models
{
    public class BudgetViewModel
    {
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public decimal MaxPrice { get; set; }
        public string Image { get; set; } = string.Empty;
        public string CardClass { get; set; } = string.Empty;
    }

    public class ThemeViewModel
    {
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
    }

    public class CollectionViewModel
    {
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string CardClass { get; set; } = string.Empty;
    }

    public class HomeViewModel
    {
        public IReadOnlyList<CategoryViewModel> Categories { get; set; } = [];
        public IReadOnlyList<BudgetViewModel> Budgets { get; set; } = [];
        public IReadOnlyList<ThemeViewModel> Themes { get; set; } = [];
        public IReadOnlyList<CollectionViewModel> Collections { get; set; } = [];
        public IReadOnlyList<ProductViewModel> FeaturedProducts { get; set; } = [];
    }

    public class CatalogFilterQueryModel
    {
        [StringLength(100, ErrorMessage = "Danh mục không hợp lệ.")]
        public string? Category { get; set; }

        [StringLength(50, ErrorMessage = "Mức giá không hợp lệ.")]
        public string? Budget { get; set; }

        [StringLength(100, ErrorMessage = "Chủ đề không hợp lệ.")]
        public string? Theme { get; set; }

        [StringLength(100, ErrorMessage = "Bộ sưu tập không hợp lệ.")]
        public string? Collection { get; set; }

        [StringLength(150, ErrorMessage = "Từ khóa tìm kiếm tối đa 150 ký tự.")]
        public string? Q { get; set; }

        [StringLength(20, ErrorMessage = "Kiểu sắp xếp không hợp lệ.")]
        public string? Sort { get; set; }
    }

    public class CatalogViewModel
    {
        public string Title { get; set; } = "Tất cả món hay trong tiệm";
        public IReadOnlyList<ProductViewModel> Products { get; set; } = [];
        public IReadOnlyList<CategoryViewModel> Categories { get; set; } = [];
        public string ActiveCategory { get; set; } = "all";
        public string ActiveBudget { get; set; } = string.Empty;
        public string ActiveTheme { get; set; } = string.Empty;
        public string ActiveCollection { get; set; } = string.Empty;
        public string SearchQuery { get; set; } = string.Empty;
        public string Sort { get; set; } = "default";
    }

    public class ProductDetailViewModel
    {
        public ProductViewModel Product { get; set; } = new();
        public IReadOnlyList<ProductViewModel> RelatedProducts { get; set; } = [];
    }

    public class QuizQueryModel
    {
        [StringLength(100, ErrorMessage = "Chủ đề không hợp lệ.")]
        public string? Theme { get; set; }

        [Range(1, 100000000, ErrorMessage = "Mức giá phải lớn hơn 0đ.")]
        public decimal? MaxPrice { get; set; }
    }

    public class QuizViewModel
    {
        public IReadOnlyList<ThemeViewModel> Themes { get; set; } = [];
        public IReadOnlyList<BudgetViewModel> Budgets { get; set; } = [];
        public string SelectedTheme { get; set; } = string.Empty;
        public decimal SelectedMaxPrice { get; set; }
        public bool HasSubmitted { get; set; }
        public IReadOnlyList<ProductViewModel> Results { get; set; } = [];
    }

    public class ContactFormModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên của bạn.")]
        [StringLength(150, ErrorMessage = "Tên tối đa 150 ký tự.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email liên hệ.")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng.")]
        [StringLength(250, ErrorMessage = "Email tối đa 250 ký tự.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập lời nhắn gửi tiệm.")]
        [StringLength(2000, ErrorMessage = "Lời nhắn tối đa 2000 ký tự.")]
        public string Message { get; set; } = string.Empty;
    }

    public class AboutViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string ResponseHours { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ContactFormModel ContactForm { get; set; } = new();
    }

    public class HeaderMenuViewModel
    {
        public string ActivePage { get; set; } = "home";
        public string SearchQuery { get; set; } = string.Empty;
        public IReadOnlyList<CategoryViewModel> Categories { get; set; } = [];
    }

    public class FooterViewModel
    {
        public IReadOnlyList<CategoryViewModel> Categories { get; set; } = [];
        public string Tagline { get; set; } = string.Empty;
        public string Copyright { get; set; } = string.Empty;
    }
}
