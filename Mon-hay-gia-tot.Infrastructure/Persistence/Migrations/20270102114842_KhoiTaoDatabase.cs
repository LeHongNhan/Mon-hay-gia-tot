using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mon_hay_gia_tot.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTaoDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaiDatTiem",
                columns: table => new
                {
                    Khoa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    GiaTri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaiDatTiem", x => x.Khoa);
                });

            migrationBuilder.CreateTable(
                name: "ChuDe",
                columns: table => new
                {
                    Ma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuongDan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TenNgan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MoTaNgan = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HinhAnh = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false),
                    DangHienThi = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChuDe", x => x.Ma);
                });

            migrationBuilder.CreateTable(
                name: "GocRieng",
                columns: table => new
                {
                    Ma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuongDan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MoTaNgan = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HinhAnh = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LopMau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false),
                    DangHienThi = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GocRieng", x => x.Ma);
                });

            migrationBuilder.CreateTable(
                name: "KeHang",
                columns: table => new
                {
                    Ma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuongDan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LopMau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false),
                    DangHienThi = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeHang", x => x.Ma);
                });

            migrationBuilder.CreateTable(
                name: "LoiNhan",
                columns: table => new
                {
                    Ma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhach = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ThuDienTu = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayXuLy = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoiNhan", x => x.Ma);
                    table.CheckConstraint("CK_LoiNhan_TrangThai", "[TrangThai] IN (N'Moi', N'DaXuLy', N'ThuRac')");
                });

            migrationBuilder.CreateTable(
                name: "MucGia",
                columns: table => new
                {
                    Ma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuongDan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MoTaNgan = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    GiaToiDa = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LopMau = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false),
                    DangHienThi = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MucGia", x => x.Ma);
                    table.CheckConstraint("CK_MucGia_GiaToiDa", "[GiaToiDa] > 0");
                });

            migrationBuilder.CreateTable(
                name: "BaiViet",
                columns: table => new
                {
                    Ma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKeHang = table.Column<int>(type: "int", nullable: true),
                    LoaiBai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NhanHienThi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TomTat = table.Column<string>(type: "nvarchar(700)", maxLength: 700, nullable: false),
                    HinhChinh = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ChuThayTheHinh = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TieuDeSeo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    MoTaSeo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NoiDungMarkdown = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    NgayDang = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SoLuotXem = table.Column<long>(type: "bigint", nullable: false),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaiViet", x => x.Ma);
                    table.CheckConstraint("CK_BaiViet_LoaiBai", "[LoaiBai] IN (N'DanhSachGoiY', N'SoSanh', N'DanhGia', N'HuongDan')");
                    table.CheckConstraint("CK_BaiViet_TrangThai", "[TrangThai] IN (N'Nhap', N'DaDang', N'An')");
                    table.ForeignKey(
                        name: "FK_BaiViet_KeHang_MaKeHang",
                        column: x => x.MaKeHang,
                        principalTable: "KeHang",
                        principalColumn: "Ma",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "SanPham",
                columns: table => new
                {
                    Ma = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKeHang = table.Column<int>(type: "int", nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TenHienThi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    GiaThamKhao = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    GiaGoc = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    ChuNhanNoi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MauNhanNoi = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MoTaNgan = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    MoTaChiTiet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HinhChinh = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LienKetTiepThi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    LaMonNoiBat = table.Column<bool>(type: "bit", nullable: false),
                    ThuTuNoiBat = table.Column<int>(type: "int", nullable: true),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ConHang = table.Column<bool>(type: "bit", nullable: false),
                    TuDongCapNhatGia = table.Column<bool>(type: "bit", nullable: false),
                    NgayCapNhatGia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LanDongBoGiaCuoi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoiDongBoCuoi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    NguonDuLieu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MaShopShopee = table.Column<long>(type: "bigint", nullable: true),
                    MaSanPhamShopee = table.Column<long>(type: "bigint", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPham", x => x.Ma);
                    table.CheckConstraint("CK_SanPham_GiaGoc", "[GiaGoc] IS NULL OR [GiaGoc] >= 0");
                    table.CheckConstraint("CK_SanPham_GiaThamKhao", "[GiaThamKhao] >= 0");
                    table.CheckConstraint("CK_SanPham_MauNhanNoi", "[MauNhanNoi] IS NULL OR [MauNhanNoi] IN (N'Xanh', N'Cam', N'Tim')");
                    table.CheckConstraint("CK_SanPham_NguonDuLieu", "[NguonDuLieu] IN (N'NhapTay', N'ShopeeApi')");
                    table.CheckConstraint("CK_SanPham_TrangThai", "[TrangThai] IN (N'Nhap', N'DangHienThi', N'An')");
                    table.ForeignKey(
                        name: "FK_SanPham_KeHang_MaKeHang",
                        column: x => x.MaKeHang,
                        principalTable: "KeHang",
                        principalColumn: "Ma",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LuotBam",
                columns: table => new
                {
                    Ma = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSanPham = table.Column<int>(type: "int", nullable: false),
                    TrangNguon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ViTriNutBam = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NguonTruyCap = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DuongDanTruocKhiBam = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    MaBamDiaChiIp = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    TrinhDuyet = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LaBot = table.Column<bool>(type: "bit", nullable: false),
                    ThoiDiemBam = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LuotBam", x => x.Ma);
                    table.ForeignKey(
                        name: "FK_LuotBam_SanPham_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SanPham",
                        principalColumn: "Ma",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SanPhamChuDe",
                columns: table => new
                {
                    MaSanPham = table.Column<int>(type: "int", nullable: false),
                    MaChuDe = table.Column<int>(type: "int", nullable: false),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPhamChuDe", x => new { x.MaSanPham, x.MaChuDe });
                    table.ForeignKey(
                        name: "FK_SanPhamChuDe_ChuDe_MaChuDe",
                        column: x => x.MaChuDe,
                        principalTable: "ChuDe",
                        principalColumn: "Ma",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SanPhamChuDe_SanPham_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SanPham",
                        principalColumn: "Ma",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SanPhamGocRieng",
                columns: table => new
                {
                    MaSanPham = table.Column<int>(type: "int", nullable: false),
                    MaGocRieng = table.Column<int>(type: "int", nullable: false),
                    ThuTuHienThi = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPhamGocRieng", x => new { x.MaSanPham, x.MaGocRieng });
                    table.ForeignKey(
                        name: "FK_SanPhamGocRieng_GocRieng_MaGocRieng",
                        column: x => x.MaGocRieng,
                        principalTable: "GocRieng",
                        principalColumn: "Ma",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SanPhamGocRieng_SanPham_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SanPham",
                        principalColumn: "Ma",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BaiViet_DuongDan",
                table: "BaiViet",
                column: "DuongDan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BaiViet_MaKeHang",
                table: "BaiViet",
                column: "MaKeHang");

            migrationBuilder.CreateIndex(
                name: "IX_BaiViet_TrangThai_ThuTuHienThi",
                table: "BaiViet",
                columns: new[] { "TrangThai", "ThuTuHienThi" });

            migrationBuilder.CreateIndex(
                name: "IX_ChuDe_DuongDan",
                table: "ChuDe",
                column: "DuongDan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GocRieng_DuongDan",
                table: "GocRieng",
                column: "DuongDan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KeHang_DuongDan",
                table: "KeHang",
                column: "DuongDan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LuotBam_MaSanPham_ThoiDiemBam",
                table: "LuotBam",
                columns: new[] { "MaSanPham", "ThoiDiemBam" });

            migrationBuilder.CreateIndex(
                name: "IX_MucGia_DuongDan",
                table: "MucGia",
                column: "DuongDan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SanPham_DuongDan",
                table: "SanPham",
                column: "DuongDan",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SanPham_MaKeHang",
                table: "SanPham",
                column: "MaKeHang");

            migrationBuilder.CreateIndex(
                name: "IX_SanPham_MaShopShopee_MaSanPhamShopee",
                table: "SanPham",
                columns: new[] { "MaShopShopee", "MaSanPhamShopee" },
                unique: true,
                filter: "[MaShopShopee] IS NOT NULL AND [MaSanPhamShopee] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SanPham_TrangThai_LaMonNoiBat_ThuTuNoiBat",
                table: "SanPham",
                columns: new[] { "TrangThai", "LaMonNoiBat", "ThuTuNoiBat" });

            migrationBuilder.CreateIndex(
                name: "IX_SanPham_TrangThai_ThuTuHienThi",
                table: "SanPham",
                columns: new[] { "TrangThai", "ThuTuHienThi" });

            migrationBuilder.CreateIndex(
                name: "IX_SanPhamChuDe_MaChuDe",
                table: "SanPhamChuDe",
                column: "MaChuDe");

            migrationBuilder.CreateIndex(
                name: "IX_SanPhamGocRieng_MaGocRieng",
                table: "SanPhamGocRieng",
                column: "MaGocRieng");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BaiViet");

            migrationBuilder.DropTable(
                name: "CaiDatTiem");

            migrationBuilder.DropTable(
                name: "LoiNhan");

            migrationBuilder.DropTable(
                name: "LuotBam");

            migrationBuilder.DropTable(
                name: "MucGia");

            migrationBuilder.DropTable(
                name: "SanPhamChuDe");

            migrationBuilder.DropTable(
                name: "SanPhamGocRieng");

            migrationBuilder.DropTable(
                name: "ChuDe");

            migrationBuilder.DropTable(
                name: "GocRieng");

            migrationBuilder.DropTable(
                name: "SanPham");

            migrationBuilder.DropTable(
                name: "KeHang");
        }
    }
}
