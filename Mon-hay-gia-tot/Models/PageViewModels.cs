namespace Mon_hay_gia_tot.Models
{
    public class HomeViewModel
    {
        public IReadOnlyList<CategoryViewModel> Categories { get; set; } = [];
        public IReadOnlyList<ProductViewModel> FeaturedProducts { get; set; } = [];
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

    public class QuizViewModel
    {
        public string SelectedTheme { get; set; } = "goc-lam-viec";
        public int SelectedMaxPrice { get; set; } = 200000;
        public bool HasSubmitted { get; set; }
        public IReadOnlyList<ProductViewModel> Results { get; set; } = [];
    }

    public class ContactFormModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
