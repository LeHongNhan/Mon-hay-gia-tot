using Microsoft.EntityFrameworkCore;
using Mon_hay_gia_tot.Domain.Constants;
using Mon_hay_gia_tot.Domain.Entities;

namespace Mon_hay_gia_tot.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(MonHayGiaTotDbContext context, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        if (!await context.KeHangs.AnyAsync(cancellationToken))
        {
            context.KeHangs.AddRange(
                new KeHang { DuongDan = "an-vat", Ten = "Ăn Vặt", HinhAnh = "/assets/images/cat-snack.png", LopMau = "cat-tile-snack", ThuTuHienThi = 1, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new KeHang { DuongDan = "gia-dung", Ten = "Gia Dụng", HinhAnh = "/assets/images/cat-pot.png", LopMau = "cat-tile-appliances", ThuTuHienThi = 2, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new KeHang { DuongDan = "do-choi", Ten = "Đồ Chơi", HinhAnh = "/assets/images/cat-bear.png", LopMau = "cat-tile-toys", ThuTuHienThi = 3, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new KeHang { DuongDan = "do-bep", Ten = "Đồ Bếp", HinhAnh = "/assets/images/cat-pan.png", LopMau = "cat-tile-kitchen", ThuTuHienThi = 4, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new KeHang { DuongDan = "nha-cua", Ten = "Nhà Cửa", HinhAnh = "/assets/images/cat-home.png", LopMau = "cat-tile-home", ThuTuHienThi = 5, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new KeHang { DuongDan = "cong-nghe", Ten = "Công Nghệ", HinhAnh = "/assets/images/cat-buds.png", LopMau = "cat-tile-tech", ThuTuHienThi = 6, DangHienThi = true, NgayTao = now, NgayCapNhat = now }
            );
            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.MucGias.AnyAsync(cancellationToken))
        {
            context.MucGias.AddRange(
                new MucGia { DuongDan = "50k", TieuDe = "Dưới 50K", MoTaNgan = "Nhỏ xinh, dễ thương", GiaToiDa = 50000m, HinhAnh = "/assets/images/prod-bunny.png", LopMau = "budget-50k", ThuTuHienThi = 1, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new MucGia { DuongDan = "100k", TieuDe = "Dưới 100K", MoTaNgan = "Dùng hằng ngày tiện lắm", GiaToiDa = 100000m, HinhAnh = "/assets/images/prod-tumbler.png", LopMau = "budget-100k", ThuTuHienThi = 2, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new MucGia { DuongDan = "200k", TieuDe = "Dưới 200K", MoTaNgan = "Nhiều món hay ho", GiaToiDa = 200000m, HinhAnh = "/assets/images/prod-fan.png", LopMau = "budget-200k", ThuTuHienThi = 3, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new MucGia { DuongDan = "500k", TieuDe = "Dưới 500K", MoTaNgan = "Xài bền, đáng tiền", GiaToiDa = 500000m, HinhAnh = "/assets/images/prod-headphones.png", LopMau = "budget-500k", ThuTuHienThi = 4, DangHienThi = true, NgayTao = now, NgayCapNhat = now }
            );
            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.ChuDes.AnyAsync(cancellationToken))
        {
            context.ChuDes.AddRange(
                new ChuDe { DuongDan = "goc-lam-viec", Ten = "Góc làm việc dễ chịu", TenNgan = "Góc làm việc", MoTaNgan = "Ngồi làm cho đỡ ngán", HinhAnh = "/assets/images/theme-desk.png", ThuTuHienThi = 1, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new ChuDe { DuongDan = "phong-tro", Ten = "Phòng trọ có gu", TenNgan = "Phòng trọ / Bếp", MoTaNgan = "Nhỏ nhưng vẫn gọn đẹp", HinhAnh = "/assets/images/theme-room.png", ThuTuHienThi = 2, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new ChuDe { DuongDan = "mon-doc-dao", Ten = "Món gì mà hay vậy?", TenNgan = "Đồ độc đáo", MoTaNgan = "Lạ lạ, vui mắt", HinhAnh = "/assets/images/theme-lamp.png", ThuTuHienThi = 3, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new ChuDe { DuongDan = "qua-tang", Ten = "Quà tặng dưới 200K", TenNgan = "Quà tặng", MoTaNgan = "Nhỏ gọn, dễ tặng", HinhAnh = "/assets/images/theme-gift.png", ThuTuHienThi = 4, DangHienThi = true, NgayTao = now, NgayCapNhat = now }
            );
            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.GocRiengs.AnyAsync(cancellationToken))
        {
            context.GocRiengs.AddRange(
                new GocRieng { DuongDan = "mon-la", Ten = "Món lạ trong tiệm", MoTaNgan = "Xem thử nha", HinhAnh = "/assets/images/col-weird.png", LopMau = "collection-mint", ThuTuHienThi = 1, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new GocRieng { DuongDan = "yeu-thich", Ten = "Khách ghé tiệm thích", MoTaNgan = "Món nhiều người hỏi", HinhAnh = "/assets/images/col-hot.png", LopMau = "collection-pink", ThuTuHienThi = 2, DangHienThi = true, NgayTao = now, NgayCapNhat = now },
                new GocRieng { DuongDan = "moi-len-ke", Ten = "Mới lên kệ", MoTaNgan = "Mới tinh luôn", HinhAnh = "/assets/images/col-new.png", LopMau = "collection-sky", ThuTuHienThi = 3, DangHienThi = true, NgayTao = now, NgayCapNhat = now }
            );
            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.SanPhams.AnyAsync(cancellationToken))
        {
            var keMap = await context.KeHangs.ToDictionaryAsync(x => x.DuongDan, x => x.Ma, cancellationToken);
            var chuDeMap = await context.ChuDes.ToDictionaryAsync(x => x.DuongDan, x => x.Ma, cancellationToken);
            var gocRiengMap = await context.GocRiengs.ToDictionaryAsync(x => x.DuongDan, x => x.Ma, cancellationToken);

            var seedItems = new[]
            {
                (Slug: "quat-mini", Name: "Quạt mini để bàn nhỏ gọn", Price: 89000m, Cat: "gia-dung", Highlight: (string?)"Đáng chú ý", Tone: (string?)MauNhanNoi.Xanh, Theme: "goc-lam-viec", Col: "yeu-thich", Featured: true, FeatOrder: (int?)1, Order: 1, Note: "Gió mát êm, mang đi đâu cũng tiện", Img: "/assets/images/prod-fan.png", Url: "https://shopee.vn/search?keyword=quat+mini+de+ban", Detail: "Quạt chạy êm với 3 mức gió nhẹ, dùng pin sạc USB-C nên để bàn học hay mang theo người đều gọn."),
                (Slug: "noi-chien-mini", Name: "Nồi chiên không dầu mini", Price: 699000m, Cat: "do-bep", Highlight: null, Tone: null, Theme: "phong-tro", Col: "yeu-thich", Featured: true, FeatOrder: 2, Order: 2, Note: "Nấu nhanh cho 1 đến 2 người", Img: "/assets/images/prod-airfryer.png", Url: "https://shopee.vn/search?keyword=noi+chien+khong+dau+mini", Detail: "Kích thước vừa vặn cho gian bếp nhỏ, lòng nồi chống dính dễ rửa, nướng khoai hay làm đồ ăn vặt rất nhanh."),
                (Slug: "den-ngu-meo", Name: "Đèn ngủ mèo ánh sáng dịu", Price: 129000m, Cat: "nha-cua", Highlight: null, Tone: MauNhanNoi.Xanh, Theme: "mon-doc-dao", Col: "mon-la", Featured: true, FeatOrder: 3, Order: 3, Note: "Ánh vàng ấm, nhìn là thấy thư giãn", Img: "/assets/images/prod-catlamp.png", Url: "https://shopee.vn/search?keyword=den+ngu+meo+silicone", Detail: "Thân đèn silicone mềm mịn, chạm nhẹ để đổi độ sáng, để đầu giường ngủ hay bàn học đều ấm mắt."),
                (Slug: "tai-nghe-mini", Name: "Tai nghe Bluetooth mini", Price: 249000m, Cat: "cong-nghe", Highlight: null, Tone: null, Theme: "goc-lam-viec", Col: "moi-len-ke", Featured: true, FeatOrder: 4, Order: 4, Note: "Bỏ túi gọn nhẹ, nghe ổn định", Img: "/assets/images/cat-buds.png", Url: "https://shopee.vn/search?keyword=tai+nghe+bluetooth+mini", Detail: "Hộp sạc nhỏ xíu bỏ vừa túi quần, kết nối nhanh, nghe nhạc hay học online hằng ngày đều ổn."),
                (Slug: "den-tho-nho", Name: "Đèn thỏ mini để bàn", Price: 49000m, Cat: "do-choi", Highlight: "Dưới 50K", Tone: MauNhanNoi.Cam, Theme: "qua-tang", Col: "mon-la", Featured: false, FeatOrder: null, Order: 5, Note: "Nhỏ nhắn, dễ thương hết nấc", Img: "/assets/images/prod-bunny.png", Url: "https://shopee.vn/search?keyword=den+ngu+con+tho+mini", Detail: "Món nhỏ trang trí bàn học hoặc làm quà tặng bạn bè vừa xinh vừa nhẹ túi tiền."),
                (Slug: "ly-giu-nhiet", Name: "Ly giữ nhiệt xanh mint", Price: 95000m, Cat: "gia-dung", Highlight: "Dưới 100K", Tone: MauNhanNoi.Xanh, Theme: "goc-lam-viec", Col: "yeu-thich", Featured: false, FeatOrder: null, Order: 6, Note: "Giữ lạnh lâu, màu dịu mắt", Img: "/assets/images/prod-tumbler.png", Url: "https://shopee.vn/search?keyword=ly+giu+nhiet+xanh+mint", Detail: "Ruột inox giữ nóng lạnh nhiều tiếng, nắp kín mang đi làm hay đi học không lo đổ nước."),
                (Slug: "tai-nghe-chup", Name: "Tai nghe chụp tai không dây", Price: 389000m, Cat: "cong-nghe", Highlight: "Đáng thử", Tone: MauNhanNoi.Tim, Theme: "goc-lam-viec", Col: "yeu-thich", Featured: false, FeatOrder: null, Order: 7, Note: "Đệm tai mềm, đeo lâu không mỏi", Img: "/assets/images/prod-headphones.png", Url: "https://shopee.vn/search?keyword=tai+nghe+chup+tai+bluetooth", Detail: "Tông kem nhã nhặn, đệm tai êm ái, hợp lúc cần tập trung làm việc hoặc thư giãn cuối tuần."),
                (Slug: "noi-xanh-pastel", Name: "Nồi nấu mì nắp kính xanh pastel", Price: 179000m, Cat: "do-bep", Highlight: "Bếp xinh", Tone: MauNhanNoi.Xanh, Theme: "phong-tro", Col: "moi-len-ke", Featured: false, FeatOrder: null, Order: 8, Note: "Nấu ăn gọn lẹ cho phòng trọ", Img: "/assets/images/cat-pot.png", Url: "https://shopee.vn/search?keyword=noi+nau+mi+xanh+pastel", Detail: "Kiểu dáng bo tròn xinh xắn, tay cầm cách nhiệt, nấu canh hay nấu mì cho 1 đến 2 người rất tiện."),
                (Slug: "chao-chong-dinh", Name: "Chảo chiên chống dính lòng sâu", Price: 159000m, Cat: "do-bep", Highlight: null, Tone: null, Theme: "phong-tro", Col: "moi-len-ke", Featured: false, FeatOrder: null, Order: 9, Note: "Chiên xào ít dầu, dễ chùi rửa", Img: "/assets/images/cat-pan.png", Url: "https://shopee.vn/search?keyword=chao+chong+dinh+mini", Detail: "Lòng chảo chống dính dùng được cả bếp từ lẫn bếp gas, kích thước vừa tay cho căn bếp nhỏ."),
                (Slug: "gau-bong-no", Name: "Gấu bông nơ nâu mềm mịn", Price: 145000m, Cat: "do-choi", Highlight: "Quà xinh", Tone: MauNhanNoi.Cam, Theme: "qua-tang", Col: "yeu-thich", Featured: false, FeatOrder: null, Order: 10, Note: "Ôm êm tay, tặng ai cũng thích", Img: "/assets/images/cat-bear.png", Url: "https://shopee.vn/search?keyword=gau+bong+nho+de+thuong", Detail: "Chất lông mịn màng kèm chiếc nơ nâu ấm áp, hợp làm quà sinh nhật hoặc để góc giường cho thêm ấm."),
                (Slug: "mo-hinh-nha-go", Name: "Mô hình nhà gỗ mini", Price: 85000m, Cat: "nha-cua", Highlight: "Món lạ", Tone: MauNhanNoi.Xanh, Theme: "phong-tro", Col: "mon-la", Featured: false, FeatOrder: null, Order: 11, Note: "Nhỏ xinh, đặt kệ sách rất hợp", Img: "/assets/images/cat-home.png", Url: "https://shopee.vn/search?keyword=mo+hinh+nha+go+mini+decor", Detail: "Ngôi nhà gỗ kèm tán cây xanh nhỏ, đặt trên bàn làm việc nhìn là thấy dịu mắt liền."),
                (Slug: "bap-rang-bo", Name: "Bắp rang bơ vị caramel hộp lớn", Price: 45000m, Cat: "an-vat", Highlight: "Dưới 50K", Tone: MauNhanNoi.Cam, Theme: "qua-tang", Col: "moi-len-ke", Featured: false, FeatOrder: null, Order: 12, Note: "Giòn rụm, thơm mùi bơ sữa", Img: "/assets/images/cat-snack.png", Url: "https://shopee.vn/search?keyword=bap+rang+bo+caramel", Detail: "Hạt bắp nổ đều phủ lớp caramel ngọt vừa, hợp để nhâm nhi lúc xem phim cuối tuần.")
            };

            foreach (var item in seedItems)
            {
                var sanPham = new SanPham
                {
                    MaKeHang = keMap[item.Cat],
                    DuongDan = item.Slug,
                    TenHienThi = item.Name,
                    GiaThamKhao = item.Price,
                    ChuNhanNoi = item.Highlight,
                    MauNhanNoi = item.Tone,
                    MoTaNgan = item.Note,
                    MoTaChiTiet = item.Detail,
                    HinhChinh = item.Img,
                    LienKetTiepThi = item.Url,
                    LaMonNoiBat = item.Featured,
                    ThuTuNoiBat = item.FeatOrder,
                    ThuTuHienThi = item.Order,
                    TrangThai = TrangThaiSanPham.DangHienThi,
                    ConHang = true,
                    TuDongCapNhatGia = true,
                    NgayCapNhatGia = now,
                    NguonDuLieu = NguonDuLieuGia.NhapTay,
                    NgayTao = now,
                    NgayCapNhat = now
                };

                sanPham.SanPhamChuDes.Add(new SanPhamChuDe
                {
                    MaChuDe = chuDeMap[item.Theme],
                    ThuTuHienThi = item.Order
                });

                sanPham.SanPhamGocRiengs.Add(new SanPhamGocRieng
                {
                    MaGocRieng = gocRiengMap[item.Col],
                    ThuTuHienThi = item.Order
                });

                context.SanPhams.Add(sanPham);
            }

            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.BaiViets.AnyAsync(cancellationToken))
        {
            context.BaiViets.AddRange(
                new BaiViet
                {
                    DuongDan = "goc-lam-viec-de-chiu",
                    LoaiBai = LoaiBaiViet.DanhSachGoiY,
                    NhanHienThi = "Góc làm việc",
                    TieuDe = "5 món nhỏ dưới 200K giúp bàn làm việc gọn gàng hơn",
                    TomTat = "Thêm một chiếc quạt mini êm ái với ly giữ nhiệt là góc ngồi làm việc đã dễ chịu hơn hẳn.",
                    HinhChinh = "/assets/images/theme-desk.png",
                    ChuThayTheHinh = "5 món nhỏ dưới 200K giúp bàn làm việc gọn gàng hơn",
                    TrangThai = TrangThaiBaiViet.DaDang,
                    NgayDang = now,
                    ThuTuHienThi = 1,
                    NgayTao = now,
                    NgayCapNhat = now
                },
                new BaiViet
                {
                    DuongDan = "phong-tro-co-gu",
                    LoaiBai = LoaiBaiViet.HuongDan,
                    NhanHienThi = "Phòng trọ có gu",
                    TieuDe = "Chọn đồ bếp và đồ trang trí cho phòng nhỏ vẫn thoáng đẹp",
                    TomTat = "Ưu tiên đồ vừa tay, tông màu gỗ và xanh dịu để căn phòng nhìn lúc nào cũng gọn gàng.",
                    HinhChinh = "/assets/images/theme-room.png",
                    ChuThayTheHinh = "Chọn đồ bếp và đồ trang trí cho phòng nhỏ vẫn thoáng đẹp",
                    TrangThai = TrangThaiBaiViet.DaDang,
                    NgayDang = now,
                    ThuTuHienThi = 2,
                    NgayTao = now,
                    NgayCapNhat = now
                },
                new BaiViet
                {
                    DuongDan = "qua-tang-duoi-200k",
                    LoaiBai = LoaiBaiViet.DanhSachGoiY,
                    NhanHienThi = "Quà tặng",
                    TieuDe = "Vài gợi ý quà dưới 200K vừa xinh vừa dùng được mỗi ngày",
                    TomTat = "Từ đèn ngủ mèo phát sáng dịu nhẹ đến gấu bông nơ nâu, món nào cũng dễ tặng.",
                    HinhChinh = "/assets/images/theme-gift.png",
                    ChuThayTheHinh = "Vài gợi ý quà dưới 200K vừa xinh vừa dùng được mỗi ngày",
                    TrangThai = TrangThaiBaiViet.DaDang,
                    NgayDang = now,
                    ThuTuHienThi = 3,
                    NgayTao = now,
                    NgayCapNhat = now
                }
            );

            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.CaiDatTiems.AnyAsync(cancellationToken))
        {
            context.CaiDatTiems.AddRange(
                new CaiDatTiem { Khoa = KhoaCaiDat.EmailLienHe, GiaTri = "hello@monhaygiatot.vn", MoTa = "Email liên hệ hiển thị ở trang Giới thiệu", NgayCapNhat = now },
                new CaiDatTiem { Khoa = KhoaCaiDat.GioPhanHoi, GiaTri = "8:30 đến 21:00 mỗi ngày", MoTa = "Giờ phản hồi tin nhắn", NgayCapNhat = now },
                new CaiDatTiem { Khoa = KhoaCaiDat.DiaChi, GiaTri = "Quận Bình Thạnh, TP. Hồ Chí Minh", MoTa = "Địa chỉ hiển thị ở trang Giới thiệu", NgayCapNhat = now },
                new CaiDatTiem { Khoa = KhoaCaiDat.KhauHieu, GiaTri = "Ghé chơi, lựa món, thấy vui là được", MoTa = "Khẩu hiệu ngắn ở chân trang", NgayCapNhat = now },
                new CaiDatTiem { Khoa = KhoaCaiDat.MoTaGioiThieu, GiaTri = "Món Hay Giá Tốt gom lại những món đồ gia dụng, ăn vặt, đồ bếp và quà tặng nhỏ xinh với mức giá dễ chịu để bạn tìm nhanh thứ mình cần.", MoTa = "Đoạn mô tả ở trang Giới thiệu", NgayCapNhat = now },
                new CaiDatTiem { Khoa = KhoaCaiDat.BanQuyen, GiaTri = "© 2025 Món Hay Giá Tốt. Cùng bạn tìm vài món hay mỗi ngày.", MoTa = "Dòng bản quyền ở chân trang", NgayCapNhat = now }
            );

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
