using Mon_hay_gia_tot.Domain.Constants;

namespace Mon_hay_gia_tot.Domain.Entities;

public class LoiNhan
{
    public int Ma { get; set; }
    public string TenKhach { get; set; } = string.Empty;
    public string ThuDienTu { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
    public string TrangThai { get; set; } = TrangThaiLoiNhan.Moi;
    public DateTime NgayGui { get; set; }
    public DateTime? NgayXuLy { get; set; }
}
