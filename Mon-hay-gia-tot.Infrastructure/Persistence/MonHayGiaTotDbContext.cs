using Microsoft.EntityFrameworkCore;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence;

public class MonHayGiaTotDbContext(DbContextOptions<MonHayGiaTotDbContext> options)
    : DbContext(options)
{
    public DbSet<KeHang> KeHangs => Set<KeHang>();
    public DbSet<SanPham> SanPhams => Set<SanPham>();
    public DbSet<ChuDe> ChuDes => Set<ChuDe>();
    public DbSet<SanPhamChuDe> SanPhamChuDes => Set<SanPhamChuDe>();
    public DbSet<GocRieng> GocRiengs => Set<GocRieng>();
    public DbSet<SanPhamGocRieng> SanPhamGocRiengs => Set<SanPhamGocRieng>();
    public DbSet<MucGia> MucGias => Set<MucGia>();
    public DbSet<BaiViet> BaiViets => Set<BaiViet>();
    public DbSet<LuotBam> LuotBams => Set<LuotBam>();
    public DbSet<LoiNhan> LoiNhans => Set<LoiNhan>();
    public DbSet<CaiDatTiem> CaiDatTiems => Set<CaiDatTiem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MonHayGiaTotDbContext).Assembly);
    }
}
