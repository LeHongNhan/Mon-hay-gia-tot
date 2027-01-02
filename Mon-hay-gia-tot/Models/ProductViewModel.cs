using System.Globalization;

namespace Mon_hay_gia_tot.Models
{
    public class ProductViewModel
    {
        private static readonly CultureInfo ViCulture = new("vi-VN");

        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public string CategoryLabel { get; set; } = string.Empty;
        public string Highlight { get; set; } = string.Empty;
        public string BadgeTone { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;

        public string FormattedPrice => string.Format(ViCulture, "{0:N0}đ", Price);
    }
}
