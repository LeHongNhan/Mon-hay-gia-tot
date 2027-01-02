namespace Mon_hay_gia_tot.Domain.Entities;

public class KeHang
{
    public int Ma { get; set; }
    public string DuongDan { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public string HinhAnh { get; set; } = string.Empty;
    public string LopMau { get; set; } = string.Empty;
    public int ThuTuHienThi { get; set; }
    public bool DangHienThi { get; set; } = true;
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public ICollection<SanPham> SanPhams { get; set; } = [];
    public ICollection<BaiViet> BaiViets { get; set; } = [];
}
