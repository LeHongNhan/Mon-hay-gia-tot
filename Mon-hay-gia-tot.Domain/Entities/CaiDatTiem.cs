namespace Mon_hay_gia_tot.Domain.Entities;

public class CaiDatTiem
{
    public string Khoa { get; set; } = string.Empty;
    public string GiaTri { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public DateTime NgayCapNhat { get; set; }
}
