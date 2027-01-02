namespace Mon_hay_gia_tot.Domain.Entities;

public class LuotBam
{
    public long Ma { get; set; }
    public int MaSanPham { get; set; }
    public string? TrangNguon { get; set; }
    public string? ViTriNutBam { get; set; }
    public string? NguonTruyCap { get; set; }
    public string? DuongDanTruocKhiBam { get; set; }
    public string? MaBamDiaChiIp { get; set; }
    public string? TrinhDuyet { get; set; }
    public bool LaBot { get; set; }
    public DateTime ThoiDiemBam { get; set; }

    public SanPham SanPham { get; set; } = null!;
}
