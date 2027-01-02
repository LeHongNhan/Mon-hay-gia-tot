using Mon_hay_gia_tot.Domain.Constants;

namespace Mon_hay_gia_tot.Domain.Entities;

public class BaiViet
{
    public int Ma { get; set; }
    public int? MaKeHang { get; set; }
    public string LoaiBai { get; set; } = LoaiBaiViet.DanhSachGoiY;
    public string DuongDan { get; set; } = string.Empty;
    public string NhanHienThi { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string TomTat { get; set; } = string.Empty;
    public string HinhChinh { get; set; } = string.Empty;
    public string? ChuThayTheHinh { get; set; }
    public string? TieuDeSeo { get; set; }
    public string? MoTaSeo { get; set; }
    public string? NoiDungMarkdown { get; set; }
    public string TrangThai { get; set; } = TrangThaiBaiViet.DaDang;
    public DateTime? NgayDang { get; set; }
    public long SoLuotXem { get; set; }
    public int ThuTuHienThi { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public KeHang? KeHang { get; set; }
}
