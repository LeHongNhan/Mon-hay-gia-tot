using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class LoiNhanConfiguration : IEntityTypeConfiguration<LoiNhan>
{
    public void Configure(EntityTypeBuilder<LoiNhan> builder)
    {
        builder.ToTable("LoiNhan", table =>
        {
            table.HasCheckConstraint("CK_LoiNhan_TrangThai", "[TrangThai] IN (N'Moi', N'DaXuLy', N'ThuRac')");
        });

        builder.HasKey(x => x.Ma);

        builder.Property(x => x.TenKhach).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ThuDienTu).HasMaxLength(250).IsRequired();
        builder.Property(x => x.NoiDung).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.TrangThai).HasMaxLength(30).IsRequired();
        builder.Property(x => x.NgayGui).HasColumnType("datetime2");
        builder.Property(x => x.NgayXuLy).HasColumnType("datetime2");
    }
}
