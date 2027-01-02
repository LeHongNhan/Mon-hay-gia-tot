namespace Mon_hay_gia_tot.Domain.Entities;

public class GocRieng
{
    public int Ma { get; set; }
    public string DuongDan { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public string? MoTaNgan { get; set; }
    public string? HinhAnh { get; set; }
    public string? LopMau { get; set; }
    public int ThuTuHienThi { get; set; }
    public bool DangHienThi { get; set; } = true;
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public ICollection<SanPhamGocRieng> SanPhamGocRiengs { get; set; } = [];
}
