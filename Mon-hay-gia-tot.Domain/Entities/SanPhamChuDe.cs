namespace Mon_hay_gia_tot.Domain.Entities;

public class SanPhamChuDe
{
    public int MaSanPham { get; set; }
    public int MaChuDe { get; set; }
    public int ThuTuHienThi { get; set; }

    public SanPham SanPham { get; set; } = null!;
    public ChuDe ChuDe { get; set; } = null!;
}
