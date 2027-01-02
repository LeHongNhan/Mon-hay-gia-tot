using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class MucGiaConfiguration : IEntityTypeConfiguration<MucGia>
{
    public void Configure(EntityTypeBuilder<MucGia> builder)
    {
        builder.ToTable("MucGia", table =>
        {
            table.HasCheckConstraint("CK_MucGia_GiaToiDa", "[GiaToiDa] > 0");
        });

        builder.HasKey(x => x.Ma);

        builder.Property(x => x.DuongDan).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.DuongDan).IsUnique();

        builder.Property(x => x.TieuDe).HasMaxLength(100).IsRequired();
        builder.Property(x => x.MoTaNgan).HasMaxLength(250);
        builder.Property(x => x.GiaToiDa).HasColumnType("decimal(18,0)");
        builder.Property(x => x.HinhAnh).HasMaxLength(1000);
        builder.Property(x => x.LopMau).HasMaxLength(100);
        builder.Property(x => x.NgayTao).HasColumnType("datetime2");
        builder.Property(x => x.NgayCapNhat).HasColumnType("datetime2");
    }
}
