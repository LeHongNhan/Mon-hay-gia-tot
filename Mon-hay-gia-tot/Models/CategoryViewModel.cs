namespace Mon_hay_gia_tot.Models
{
    public class CategoryViewModel
    {
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string TileClass { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }
}
