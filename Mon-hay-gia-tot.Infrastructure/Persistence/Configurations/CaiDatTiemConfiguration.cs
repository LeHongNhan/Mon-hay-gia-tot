using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Configurations;

public class CaiDatTiemConfiguration : IEntityTypeConfiguration<CaiDatTiem>
{
    public void Configure(EntityTypeBuilder<CaiDatTiem> builder)
    {
        builder.ToTable("CaiDatTiem");
        builder.HasKey(x => x.Khoa);

        builder.Property(x => x.Khoa).HasMaxLength(150).IsRequired();
        builder.Property(x => x.GiaTri).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.MoTa).HasMaxLength(500);
        builder.Property(x => x.NgayCapNhat).HasColumnType("datetime2");
    }
}
