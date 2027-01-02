using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class ChuDeConfiguration : IEntityTypeConfiguration<ChuDe>
{
    public void Configure(EntityTypeBuilder<ChuDe> builder)
    {
        builder.ToTable("ChuDe");
        builder.HasKey(x => x.Ma);

        builder.Property(x => x.DuongDan).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.DuongDan).IsUnique();

        builder.Property(x => x.Ten).HasMaxLength(150).IsRequired();
        builder.Property(x => x.TenNgan).HasMaxLength(100);
        builder.Property(x => x.MoTaNgan).HasMaxLength(250);
        builder.Property(x => x.HinhAnh).HasMaxLength(1000);
        builder.Property(x => x.NgayTao).HasColumnType("datetime2");
        builder.Property(x => x.NgayCapNhat).HasColumnType("datetime2");
    }
}
