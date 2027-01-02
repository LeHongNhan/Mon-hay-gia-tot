namespace Mon_hay_gia_tot.Domain.Entities;

public class MucGia
{
    public int Ma { get; set; }
    public string DuongDan { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string? MoTaNgan { get; set; }
    public decimal GiaToiDa { get; set; }
    public string? HinhAnh { get; set; }
    public string? LopMau { get; set; }
    public int ThuTuHienThi { get; set; }
    public bool DangHienThi { get; set; } = true;
    public DateTime NgayTao { get; set; }
    public DateTime NgayCapNhat { get; set; }
}
