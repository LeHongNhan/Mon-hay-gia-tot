using Mon_hay_gia_tot.Domain.Constants;

namespace Mon_hay_gia_tot.Domain.Entities;

public class SanPham
{
    public int Ma { get; set; }
    public int MaKeHang { get; set; }
    public string DuongDan { get; set; } = string.Empty;
    public string TenHienThi { get; set; } = string.Empty;
    public decimal GiaThamKhao { get; set; }
    public decimal? GiaGoc { get; set; }
    public string? ChuNhanNoi { get; set; }
    public string? MauNhanNoi { get; set; }
    public string MoTaNgan { get; set; } = string.Empty;
    public string MoTaChiTiet { get; set; } = string.Empty;
    public string HinhChinh { get; set; } = string.Empty;
    public string LienKetTiepThi { get; set; } = string.Empty;
    public bool LaMonNoiBat { get; set; }
    public int? ThuTuNoiBat { get; set; }
    public int ThuTuHienThi { get; set; }
    public string TrangThai { get; set; } = TrangThaiSanPham.DangHienThi;
    public bool ConHang { get; set; } = true;
    public bool TuDongCapNhatGia { get; set; } = true;
    public DateTime NgayCapNhatGia { get; set; }
    public DateTime? LanDongBoGiaCuoi { get; set; }
    public string? LoiDongBoCuoi { get; set; }
    public string NguonDuLieu { get; set; } = NguonDuLieuGia.NhapTay;
    public long? MaShopShopee { get; set; }
    public long? MaSanPhamShopee { get; set; }
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public KeHang KeHang { get; set; } = null!;
    public ICollection<SanPhamChuDe> SanPhamChuDes { get; set; } = [];
    public ICollection<SanPhamGocRieng> SanPhamGocRiengs { get; set; } = [];
    public ICollection<LuotBam> LuotBams { get; set; } = [];
}
