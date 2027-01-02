namespace Mon_hay_gia_tot.Domain.Entities;

public class SanPhamGocRieng
{
    public int MaSanPham { get; set; }
    public int MaGocRieng { get; set; }
    public int ThuTuHienThi { get; set; }

    public SanPham SanPham { get; set; } = null!;
    public GocRieng GocRieng { get; set; } = null!;
}
