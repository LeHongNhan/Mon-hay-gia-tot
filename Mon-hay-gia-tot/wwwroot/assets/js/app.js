const PRODUCTS = [
  {
    id: "quat-mini",
    name: "Quạt mini để bàn - Nhỏ gọn, tiện mang theo",
    price: 89000,
    category: "gia-dung",
    categoryLabel: "Gia dụng",
    highlight: "Món đáng chú ý",
    badgeTone: "bg-[#4c8c4a] text-white",
    budget: "200k",
    theme: "goc-lam-viec",
    collection: "yeu-thich",
    note: "Gió mát mọi lúc, mọi nơi.",
    image: "assets/images/prod-fan.png",
    shopeeUrl: "https://shopee.vn/search?keyword=quat+mini+de+ban",
    detail: "Quạt mini để bàn chạy êm, 3 cấp độ gió nhẹ nhàng, pin sạc USB-C tiện đặt ở góc làm việc hoặc mang đi học."
  },
  {
    id: "noi-chien-mini",
    name: "Nồi chiên không dầu mini - Dễ nấu, tốt cho sức khỏe",
    price: 699000,
    category: "do-bep",
    categoryLabel: "Đồ bếp",
    highlight: "",
    badgeTone: "",
    budget: "500k",
    theme: "phong-tro",
    collection: "yeu-thich",
    note: "Món ngon dễ dàng hơn.",
    image: "assets/images/prod-airfryer.png",
    shopeeUrl: "https://shopee.vn/search?keyword=noi+chien+khong+dau+mini",
    detail: "Dung tích gọn nhẹ phù hợp 1-2 người, khay chống dính dễ vệ sinh, nướng khoai, gà, bánh mì giòn rụm trong 10 phút."
  },
  {
    id: "den-ngu-meo",
    name: "Đèn ngủ mèo dễ thương - Ánh sáng dịu nhẹ",
    price: 129000,
    category: "nha-cua",
    categoryLabel: "Nhà cửa",
    highlight: "",
    badgeTone: "bg-[#4c8c4a] text-white",
    budget: "200k",
    theme: "mon-doc-dao",
    collection: "mon-la",
    note: "Cho giấc ngủ ngon hơn.",
    image: "assets/images/prod-catlamp.png",
    shopeeUrl: "https://shopee.vn/search?keyword=den+ngu+meo+silicone",
    detail: "Đèn silicone mềm mịn bóp nhẹ là đổi độ sáng, ánh vàng ấm giúp phòng ngủ hay bàn học thư giãn hơn hẳn."
  },
  {
    id: "tai-nghe-mini",
    name: "Tai nghe Bluetooth mini - Gọn nhẹ, âm hay",
    price: 249000,
    category: "cong-nghe",
    categoryLabel: "Công nghệ",
    highlight: "",
    badgeTone: "",
    budget: "500k",
    theme: "goc-lam-viec",
    collection: "moi-len-ke",
    note: "Trải nghiệm âm thanh tốt hơn.",
    image: "assets/images/cat-buds.png",
    shopeeUrl: "https://shopee.vn/search?keyword=tai+nghe+bluetooth+mini",
    detail: "Hộp sạc nhỏ bỏ túi, kết nối ổn định, âm thanh cân bằng cho nghe nhạc, học online và gọi điện hằng ngày."
  },
  {
    id: "den-tho-nho",
    name: "Đèn thỏ mini để bàn - Nhỏ xinh dưới 50K",
    price: 49000,
    category: "do-choi",
    categoryLabel: "Đồ chơi",
    highlight: "Dưới 50K",
    badgeTone: "bg-[#e66f22] text-white",
    budget: "50k",
    theme: "qua-tang",
    collection: "mon-la",
    note: "Nhỏ nhắn, dễ thương hết nấc.",
    image: "assets/images/prod-bunny.png",
    shopeeUrl: "https://shopee.vn/search?keyword=den+ngu+con+tho+mini",
    detail: "Món nhỏ trang trí bàn học hoặc làm quà tặng bạn bè cực xinh với mức giá nhẹ nhàng dưới 50K."
  },
  {
    id: "ly-giu-nhiet",
    name: "Ly giữ nhiệt xanh mint - Giữ lạnh cả ngày",
    price: 95000,
    category: "gia-dung",
    categoryLabel: "Gia dụng",
    highlight: "Dưới 100K",
    badgeTone: "bg-[#4c8c4a] text-white",
    budget: "100k",
    theme: "goc-lam-viec",
    collection: "yeu-thich",
    note: "Đồ hữu ích, đáng thử.",
    image: "assets/images/prod-tumbler.png",
    shopeeUrl: "https://shopee.vn/search?keyword=ly+giu+nhiet+xanh+mint",
    detail: "Ruột inox giữ nóng lạnh 6-8 tiếng, màu xanh mint dịu mắt, nắp kín mang đi làm hay đi học đều tiện."
  },
  {
    id: "tai-nghe-chup",
    name: "Tai nghe chụp tai không dây - Êm tai, pin lâu",
    price: 389000,
    category: "cong-nghe",
    categoryLabel: "Công nghệ",
    highlight: "Đáng đầu tư",
    badgeTone: "bg-[#7c5cbf] text-white",
    budget: "500k",
    theme: "goc-lam-viec",
    collection: "yeu-thich",
    note: "Đệm tai mềm, nghe lâu không mỏi.",
    image: "assets/images/prod-headphones.png",
    shopeeUrl: "https://shopee.vn/search?keyword=tai+nghe+chup+tai+bluetooth",
    detail: "Tông kem thanh lịch, đệm tai da mềm thoáng khí, phù hợp làm việc tập trung và giải trí cuối tuần."
  },
  {
    id: "noi-xanh-pastel",
    name: "Nồi nấu mì nắp kính xanh pastel - Gọn nhẹ",
    price: 179000,
    category: "do-bep",
    categoryLabel: "Đồ bếp",
    highlight: "Bếp xinh",
    badgeTone: "bg-[#4c8c4a] text-white",
    budget: "200k",
    theme: "phong-tro",
    collection: "moi-len-ke",
    note: "Nấu ăn nhanh cho phòng trọ.",
    image: "assets/images/cat-pot.png",
    shopeeUrl: "https://shopee.vn/search?keyword=noi+nau+mi+xanh+pastel",
    detail: "Thiết kế bo tròn đáng yêu, tay cầm cách nhiệt chắc chắn, nấu canh hay mì cho 1-2 người cực tiện."
  },
  {
    id: "chao-chong-dinh",
    name: "Chảo chiên chống dính lòng sâu - Dễ chùi rửa",
    price: 159000,
    category: "do-bep",
    categoryLabel: "Đồ bếp",
    highlight: "",
    badgeTone: "",
    budget: "200k",
    theme: "phong-tro",
    collection: "moi-len-ke",
    note: "Chiên xào ít dầu, gọn nhẹ.",
    image: "assets/images/cat-pan.png",
    shopeeUrl: "https://shopee.vn/search?keyword=chao+chong+dinh+mini",
    detail: "Lớp phủ chống dính bền đẹp, dùng được trên bếp từ và bếp gas, kích thước vừa vặn cho căn bếp nhỏ."
  },
  {
    id: "gau-bong-no",
    name: "Gấu bông nơ nâu mềm mịn - Quà tặng xinh",
    price: 145000,
    category: "do-choi",
    categoryLabel: "Đồ chơi",
    highlight: "Quà xinh",
    badgeTone: "bg-[#e66f22] text-white",
    budget: "200k",
    theme: "qua-tang",
    collection: "yeu-thich",
    note: "Dễ chọn, dễ thương.",
    image: "assets/images/cat-bear.png",
    shopeeUrl: "https://shopee.vn/search?keyword=gau+bong+nho+de+thuong",
    detail: "Lông bông êm tay, đường may tỉ mỉ kèm nơ nâu ấm áp, thích hợp làm quà sinh nhật hoặc trang trí giường ngủ."
  },
  {
    id: "mo-hinh-nha-go",
    name: "Mô hình nhà gỗ mini - Decor góc học tập",
    price: 85000,
    category: "nha-cua",
    categoryLabel: "Nhà cửa",
    highlight: "Món lạ",
    badgeTone: "bg-[#4c8c4a] text-white",
    budget: "100k",
    theme: "phong-tro",
    collection: "mon-la",
    note: "Nhỏ mà vẫn đẹp.",
    image: "assets/images/cat-home.png",
    shopeeUrl: "https://shopee.vn/search?keyword=mo+hinh+nha+go+mini+decor",
    detail: "Chi tiết gỗ ấm áp kèm cây xanh mini, đặt trên kệ sách hoặc bàn làm việc nhìn là thấy dịu mắt."
  },
  {
    id: "bap-rang-bo",
    name: "Bắp rang bơ vị caramel hộp lớn - Ăn vặt vui",
    price: 45000,
    category: "an-vat",
    categoryLabel: "Ăn vặt",
    highlight: "Dưới 50K",
    badgeTone: "bg-[#e66f22] text-white",
    budget: "50k",
    theme: "qua-tang",
    collection: "moi-len-ke",
    note: "Giòn rụm thơm lừng bơ sữa.",
    image: "assets/images/cat-snack.png",
    shopeeUrl: "https://shopee.vn/search?keyword=bap+rang+bo+caramel",
    detail: "Hạt bắp nổ đều phủ caramel ngọt dịu, hợp để nhâm nhi khi xem phim hoặc chia sẻ cùng bạn bè."
  }
];

const CATEGORIES = [
  { slug: "an-vat", name: "Ăn Vặt", image: "assets/images/cat-snack.png", tileClass: "cat-tile-snack" },
  { slug: "gia-dung", name: "Gia Dụng", image: "assets/images/cat-pot.png", tileClass: "cat-tile-appliances" },
  { slug: "do-choi", name: "Đồ Chơi", image: "assets/images/cat-bear.png", tileClass: "cat-tile-toys" },
  { slug: "do-bep", name: "Đồ Bếp", image: "assets/images/cat-pan.png", tileClass: "cat-tile-kitchen" },
  { slug: "nha-cua", name: "Nhà Cửa", image: "assets/images/cat-home.png", tileClass: "cat-tile-home" },
  { slug: "cong-nghe", name: "Công Nghệ", image: "assets/images/cat-buds.png", tileClass: "cat-tile-tech" }
];

const POSTS = [
  {
    slug: "goc-lam-viec-de-chiu",
    tag: "Góc làm việc",
    title: "5 món nhỏ dưới 200K giúp bàn làm việc gọn gàng và dễ chịu hơn",
    excerpt: "Chỉ cần thêm một chiếc quạt mini êm ái, ly giữ nhiệt và vài điểm nhấn ấm áp là góc ngồi làm việc đã khác hẳn.",
    image: "assets/images/theme-desk.png"
  },
  {
    slug: "phong-tro-co-gu",
    tag: "Phòng trọ có gu",
    title: "Cách chọn đồ bếp và decor cho phòng trọ nhỏ mà vẫn thoáng đẹp",
    excerpt: "Ưu tiên đồ đa năng kích thước vừa phải và tông màu gỗ – xanh pastel để căn phòng trông rộng rãi hơn.",
    image: "assets/images/theme-room.png"
  },
  {
    slug: "qua-tang-duoi-200k",
    tag: "Quà tặng",
    title: "Gợi ý quà tặng dưới 200K vừa thiết thực vừa dễ thương",
    excerpt: "Từ đèn ngủ mèo phát sáng dịu nhẹ đến gấu bông nơ nâu, những món quà nhỏ nhưng dùng được mỗi ngày.",
    image: "assets/images/theme-gift.png"
  }
];

const page = document.body.dataset.page || "home";
const params = new URLSearchParams(window.location.search);
let cart = JSON.parse(localStorage.getItem("mhgt-cart") || "[]");

function formatMoney(v) {
  return new Intl.NumberFormat("vi-VN").format(v) + "đ";
}

function svgIcon(name, cls = "w-4 h-4") {
  const map = {
    cartBrand: `<svg class="${cls}" viewBox="0 0 40 40" fill="none" aria-hidden="true"><rect x="3" y="5" width="34" height="30" rx="10" fill="#FFF1D6"/><path d="M9 12h4l3 13h13l3-9H15" stroke="#E66F22" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"/><circle cx="18" cy="29" r="2.2" fill="#27532C"/><circle cx="28" cy="29" r="2.2" fill="#27532C"/><path d="M22 9l2.5 3.5L28 10" stroke="#F6C945" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"/></svg>`,
    home: `<svg class="${cls}" viewBox="0 0 20 20" fill="currentColor" aria-hidden="true"><path d="M10.7 2.3a1 1 0 0 0-1.4 0l-6.5 6A1 1 0 0 0 3.5 10H5v6a1 1 0 0 0 1 1h3v-4h2v4h3a1 1 0 0 0 1-1v-6h1.5a1 1 0 0 0 .7-1.7l-6.5-6Z"/></svg>`,
    doc: `<svg class="${cls}" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="1.8" aria-hidden="true"><rect x="4" y="3" width="12" height="14" rx="2"/><path d="M7 7h6M7 10.5h6M7 14h4" stroke-linecap="round"/></svg>`,
    chevronDown: `<svg class="${cls}" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="m6 8 4 4 4-4" stroke-linecap="round" stroke-linejoin="round"/></svg>`,
    chevronRight: `<svg class="${cls}" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="m8 5 5 5-5 5" stroke-linecap="round" stroke-linejoin="round"/></svg>`,
    starGold: `<svg class="${cls}" viewBox="0 0 24 24" fill="#F6C945" stroke="#E0A822" stroke-width="1.4" aria-hidden="true"><path d="m12 2.5 2.9 5.9 6.5.9-4.7 4.6 1.1 6.5L12 17.3l-5.8 3.1 1.1-6.5-4.7-4.6 6.5-.9L12 2.5Z"/></svg>`,
    search: `<svg class="${cls}" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><circle cx="9" cy="9" r="5.5"/><path d="m13.5 13.5 3.5 3.5" stroke-linecap="round"/></svg>`,
    sun: `<svg class="${cls}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" aria-hidden="true"><circle cx="12" cy="12" r="4"/><path d="M12 2v2.5M12 19.5V22M4.9 4.9l1.8 1.8M17.3 17.3l1.8 1.8M2 12h2.5M19.5 12H22M4.9 19.1l1.8-1.8M17.3 6.7l1.8-1.8" stroke-linecap="round"/></svg>`,
    arrowRight: `<svg class="${cls}" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M4 10h11M11 5l5 5-5 5" stroke-linecap="round" stroke-linejoin="round"/></svg>`,
    external: `<svg class="${cls}" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="1.9" aria-hidden="true"><path d="M7 13 15 5M9 5h6v6" stroke-linecap="round" stroke-linejoin="round"/></svg>`,
    piggy: `<svg class="${cls}" viewBox="0 0 28 28" fill="none" aria-hidden="true"><ellipse cx="14" cy="15" rx="9.5" ry="7.5" fill="#F8A5B0" stroke="#D96B7C" stroke-width="1.5"/><circle cx="18" cy="13.5" r="1.1" fill="#4E2A30"/><path d="M11 9.5c1.5-1 4.5-1 6 0" stroke="#D96B7C" stroke-width="1.6" stroke-linecap="round"/><rect x="21.5" y="13.5" width="3" height="3.2" rx="1" fill="#F48A99"/><path d="M9 21v2.5M18 21v2.5M8 10.5l-2-2.5" stroke="#D96B7C" stroke-width="1.8" stroke-linecap="round"/></svg>`,
    flame: `<svg class="${cls}" viewBox="0 0 28 28" fill="none" aria-hidden="true"><path d="M14.5 3.5c1.5 4.2-2.2 6.4-.8 9.4 1-.9 2.3-2.5 2.7-4.3 3.2 2.3 4.8 5.8 4.1 9.3-.7 3.7-3.6 6.1-7 6.1-3.8 0-6.8-2.8-6.8-6.9 0-3.6 2.3-6.6 5.4-8.8.8-.6 1.7-2.6 2.4-4.8Z" fill="#FF7B29" stroke="#D9530E" stroke-width="1.3"/><path d="M13.5 14.2c1.4 1.6 2.1 3 1.7 4.7-.4 1.5-1.4 2.4-2.8 2.4-1.4 0-2.5-1.1-2.5-2.6 0-1.9 1.5-3.2 3.6-4.5Z" fill="#FFD166"/></svg>`,
    gift: `<svg class="${cls}" viewBox="0 0 28 28" fill="none" aria-hidden="true"><rect x="4" y="11" width="20" height="13" rx="2.5" fill="#F9B4C0" stroke="#D95E75" stroke-width="1.5"/><rect x="3" y="8" width="22" height="4.5" rx="1.5" fill="#FFD166" stroke="#D98A1E" stroke-width="1.4"/><path d="M14 8v16" stroke="#E65C3A" stroke-width="2.4"/><path d="M14 8c-2.5-3-5.5-2-4.5.3C10 9.4 12.2 8.7 14 8Zm0 0c2.5-3 5.5-2 4.5.3-.5 1.1-2.7.4-4.5-.3Z" fill="#FF845B" stroke="#D9530E" stroke-width="1.2"/></svg>`,
    heart: `<svg class="${cls}" viewBox="0 0 20 20" fill="#E66F22" aria-hidden="true"><path d="M10 17.2S3 12.8 3 7.6A4.1 4.1 0 0 1 10 5a4.1 4.1 0 0 1 7 2.6c0 5.2-7 9.6-7 9.6Z"/></svg>`,
    leaf: `<svg class="${cls}" viewBox="0 0 24 24" fill="none" aria-hidden="true"><path d="M19.5 4.5C11 4 5.5 8.5 6 16.5c7.5.5 13-3.5 13.5-12Z" fill="#82B366" stroke="#4D7A36" stroke-width="1.5"/><path d="M5 20c3-5 6.5-8.5 11.5-11.5" stroke="#4D7A36" stroke-width="1.6" stroke-linecap="round"/></svg>`,
    doodleHeart: `<svg class="${cls}" viewBox="0 0 32 32" fill="none" aria-hidden="true"><path d="M13 11.5c1.5-2.5 5-2 5.2.8.2 3-4.6 6.2-6 7.2-1.8-1-5.5-3.6-5.2-6.8.2-2.6 3.8-3 6-1.2Z" fill="#FF9E44" stroke="#E06419" stroke-width="1.6"/><path d="M22 6l1.5-2.5M25.5 9.5l2.5-.8" stroke="#E66F22" stroke-width="1.8" stroke-linecap="round"/></svg>`,
    storefront: `<svg class="${cls}" viewBox="0 0 140 84" fill="none" aria-hidden="true"><ellipse cx="22" cy="70" rx="14" ry="8" fill="#B5CFA0"/><ellipse cx="118" cy="70" rx="16" ry="9" fill="#B5CFA0"/><circle cx="24" cy="54" r="14" fill="#99BD82"/><circle cx="116" cy="52" r="16" fill="#99BD82"/><rect x="38" y="34" width="64" height="42" rx="4" fill="#FFFDF6" stroke="#C9B99B" stroke-width="2"/><path d="M32 35l7-14h62l7 14H32Z" fill="#E87D4B"/><path d="M44 21v14M56 21v14M68 21v14M80 21v14M92 21v14" stroke="#FFF8EB" stroke-width="3"/><rect x="61" y="48" width="18" height="28" rx="3" fill="#B5895A"/><rect x="44" y="45" width="12" height="12" rx="2" fill="#B8DCE8" stroke="#8EB3C2" stroke-width="1.5"/><rect x="84" y="45" width="12" height="12" rx="2" fill="#B8DCE8" stroke="#8EB3C2" stroke-width="1.5"/><path d="M10 76h120" stroke="#A7C491" stroke-width="3" stroke-linecap="round"/></svg>`,
    fb: `<svg class="${cls}" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><path d="M13.5 21v-7.5H16l.4-3h-2.9V8.6c0-.9.3-1.5 1.5-1.5h1.5V4.4c-.3 0-1.2-.1-2.2-.1-2.2 0-3.7 1.3-3.7 3.8v2.4H8v3h2.6V21h2.9Z"/></svg>`,
    yt: `<svg class="${cls}" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><path d="M21.2 7.2a2.7 2.7 0 0 0-1.9-1.9C17.6 4.8 12 4.8 12 4.8s-5.6 0-7.3.5a2.7 2.7 0 0 0-1.9 1.9C2.3 8.9 2.3 12 2.3 12s0 3.1.5 4.8a2.7 2.7 0 0 0 1.9 1.9c1.7.5 7.3.5 7.3.5s5.6 0 7.3-.5a2.7 2.7 0 0 0 1.9-1.9c.5-1.7.5-4.8.5-4.8s0-3.1-.5-4.8ZM10 15.1V8.9l5.2 3.1-5.2 3.1Z"/></svg>`,
    tt: `<svg class="${cls}" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><path d="M16.6 5.8A4.2 4.2 0 0 0 19.5 7v2.7a6.9 6.9 0 0 1-3-0.8v5.5a5.2 5.2 0 1 1-4.5-5.1v2.8a2.4 2.4 0 1 0 1.7 2.3V3h2.9a4.2 4.2 0 0 0 0 2.8Z"/></svg>`,
    bag: `<svg class="${cls}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" aria-hidden="true"><path d="M6 8h12l-1 12H7L6 8Z"/><path d="M9 8V6a3 3 0 0 1 6 0v2"/></svg>`,
    menu: `<svg class="${cls}" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M4 7h16M4 12h16M4 17h16" stroke-linecap="round"/></svg>`,
    check: `<svg class="${cls}" viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="2.2" aria-hidden="true"><path d="m4.5 10.5 3.5 3.5 7.5-8" stroke-linecap="round" stroke-linejoin="round"/></svg>`
  };
  return map[name] || "";
}

function renderHeader() {
  const count = cart.reduce((n, item) => n + item.qty, 0);
  const currentQuery = params.get("q") || "";
  document.querySelector("#site-header").innerHTML = `
    <header class="site-header sticky top-0 z-40">
      <div class="max-w-[1160px] mx-auto px-4 sm:px-6 h-16 flex items-center justify-between gap-4">
        <a href="index.html" class="flex items-center gap-2.5 shrink-0">
          ${svgIcon("cartBrand", "w-10 h-10")}
          <span class="leading-tight">
            <span class="block font-display text-lg font-bold text-[#27532c]">Món Hay</span>
            <span class="block font-display text-sm font-bold text-[#e66f22] -mt-1">Giá Tốt</span>
          </span>
        </a>

        <nav class="hidden md:flex items-center gap-1.5 lg:gap-2" aria-label="Điều hướng chính">
          <a href="index.html" class="nav-pill ${page === "home" ? "is-active" : ""}">
            ${svgIcon("home", "w-4 h-4")}
            <span>Trang chủ</span>
          </a>
          <a href="posts.html" class="nav-pill ${page === "posts" ? "is-active" : ""}">
            ${svgIcon("doc", "w-4 h-4")}
            <span>Bài viết</span>
          </a>
          <div class="relative nav-dropdown">
            <a href="category.html" class="nav-pill ${page === "category" || page === "shop" ? "is-active" : ""}">
              <span>Danh mục</span>
              ${svgIcon("chevronDown", "w-4 h-4")}
            </a>
            <div class="dropdown-panel absolute left-0 top-full pt-2 w-52">
              <div class="surface-card rounded-2xl p-2 grid gap-1">
                ${CATEGORIES.map(c => `<a href="shop.html?category=${c.slug}" class="px-3 py-2 rounded-xl text-sm font-medium hover:bg-[#f4e8d2] transition">${c.name}</a>`).join("")}
                <a href="shop.html" class="px-3 py-2 rounded-xl text-sm font-bold text-[#e66f22] border-t border-[#ebe3d3] mt-1 pt-2">Xem tất cả sản phẩm</a>
              </div>
            </div>
          </div>
          <a href="quiz.html" class="nav-pill ${page === "quiz" ? "is-active" : ""}">
            ${svgIcon("starGold", "w-4 h-4")}
            <span>Trắc nghiệm</span>
          </a>
        </nav>

        <div class="flex items-center gap-2.5">
          <form id="header-search-form" class="hidden sm:flex items-center bg-white border border-[#e6decb] rounded-full pl-3 pr-1.5 py-1 w-36 lg:w-52 focus-within:border-[#e66f22] transition">
            <input type="search" name="q" value="${currentQuery}" placeholder="Tìm món hay..." class="w-full bg-transparent text-sm text-[#253b27] placeholder-[#8e958b] outline-none">
            <button type="submit" aria-label="Tìm kiếm" class="p-1.5 rounded-full text-[#5c685d] hover:text-[#e66f22]">
              ${svgIcon("search", "w-4 h-4")}
            </button>
          </form>

          <button type="button" id="theme-toggle" aria-label="Đổi giao diện sáng tối" class="w-9 h-9 rounded-full border border-[#e6decb] bg-white/80 flex items-center justify-center text-[#5c685d] hover:border-[#e66f22] hover:text-[#e66f22] transition">
            ${svgIcon("sun", "w-4 h-4")}
          </button>

          <a href="cart.html" aria-label="Giỏ hàng" class="relative w-9 h-9 rounded-full border border-[#e6decb] bg-white/80 flex items-center justify-center text-[#27532c] hover:border-[#e66f22] transition">
            ${svgIcon("bag", "w-4 h-4")}
            <span data-cart-count class="absolute -top-1 -right-1 min-w-[18px] h-[18px] px-1 rounded-full bg-[#e66f22] text-white text-[10px] font-bold flex items-center justify-center">${count}</span>
          </a>

          <button type="button" id="mobile-nav-btn" aria-label="Mở menu" class="md:hidden w-9 h-9 rounded-full border border-[#e6decb] bg-white/80 flex items-center justify-center">
            ${svgIcon("menu", "w-4 h-4")}
          </button>
        </div>
      </div>

      <div id="mobile-nav" class="hidden lg:hidden border-t border-[#ebe3d3] px-4 py-3 space-y-2 bg-[#fbf8f2]">
        <form id="mobile-search-form" class="flex items-center bg-white border border-[#e6decb] rounded-full pl-3.5 pr-1.5 py-1">
          <input type="search" name="q" value="${currentQuery}" placeholder="Tìm món hay..." class="w-full bg-transparent text-sm outline-none">
          <button type="submit" aria-label="Tìm kiếm" class="p-1.5 text-[#5c685d]">${svgIcon("search", "w-4 h-4")}</button>
        </form>
        <div class="grid grid-cols-2 gap-2 pt-1">
          <a href="index.html" class="nav-pill ${page === "home" ? "is-active" : ""}">Trang chủ</a>
          <a href="posts.html" class="nav-pill ${page === "posts" ? "is-active" : ""}">Bài viết</a>
          <a href="category.html" class="nav-pill ${page === "category" ? "is-active" : ""}">Danh mục</a>
          <a href="quiz.html" class="nav-pill ${page === "quiz" ? "is-active" : ""}">Trắc nghiệm</a>
        </div>
      </div>
    </header>`;
}

function renderFooter() {
  document.querySelector("#site-footer").innerHTML = `
    <footer class="site-footer mt-12">
      <div class="max-w-[1160px] mx-auto px-4 sm:px-6 py-10 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-12 gap-8 items-start">
        <div class="lg:col-span-3 space-y-2">
          <a href="index.html" class="inline-flex items-center gap-2.5">
            ${svgIcon("cartBrand", "w-9 h-9")}
            <span class="leading-tight">
              <span class="block font-display text-lg font-bold text-white">Món Hay</span>
              <span class="block font-display text-sm font-bold text-[#f6c945] -mt-1">Giá Tốt</span>
            </span>
          </a>
          <p class="text-xs text-[#c7d4bf]">Khám phá - Lựa chọn - Tận hưởng</p>
        </div>

        <div class="lg:col-span-3">
          <h3 class="text-sm font-bold text-white mb-3">Danh mục chính</h3>
          <div class="grid grid-cols-3 gap-x-3 gap-y-1.5 text-xs text-[#c7d4bf]">
            <a href="shop.html?category=an-vat" class="hover:text-[#f6c945]">Ăn Vặt</a>
            <a href="shop.html?category=gia-dung" class="hover:text-[#f6c945]">Gia Dụng</a>
            <a href="shop.html?category=do-choi" class="hover:text-[#f6c945]">Đồ Chơi</a>
            <a href="shop.html?category=do-bep" class="hover:text-[#f6c945]">Đồ Bếp</a>
            <a href="shop.html?category=nha-cua" class="hover:text-[#f6c945]">Nhà Cửa</a>
            <a href="shop.html?category=cong-nghe" class="hover:text-[#f6c945]">Công Nghệ</a>
          </div>
        </div>

        <div class="lg:col-span-2">
          <h3 class="text-sm font-bold text-white mb-3">Về chúng tôi</h3>
          <div class="grid gap-1.5 text-xs text-[#c7d4bf]">
            <a href="about.html" class="hover:text-[#f6c945]">Giới thiệu</a>
            <a href="about.html#lien-he" class="hover:text-[#f6c945]">Liên hệ</a>
          </div>
        </div>

        <div class="lg:col-span-2">
          <h3 class="text-sm font-bold text-white mb-3">Theo dõi chúng tôi</h3>
          <div class="flex items-center gap-3 text-[#d9e4d3]">
            <a href="about.html#ket-noi" aria-label="Facebook" class="w-8 h-8 rounded-full bg-white/10 flex items-center justify-center hover:bg-[#e66f22] transition">${svgIcon("fb", "w-4 h-4")}</a>
            <a href="about.html#ket-noi" aria-label="YouTube" class="w-8 h-8 rounded-full bg-white/10 flex items-center justify-center hover:bg-[#e66f22] transition">${svgIcon("yt", "w-4 h-4")}</a>
            <a href="about.html#ket-noi" aria-label="TikTok" class="w-8 h-8 rounded-full bg-white/10 flex items-center justify-center hover:bg-[#e66f22] transition">${svgIcon("tt", "w-4 h-4")}</a>
          </div>
        </div>

        <div class="lg:col-span-2 lg:flex lg:justify-end">
          <a href="category.html" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-2xl border border-white/20 bg-white/5 text-xs text-center text-[#e8efe2] hover:bg-white/10 transition">
            <span>Một tiệm tạp hóa nhỏ trên Internet</span>
            ${svgIcon("heart", "w-3.5 h-3.5 shrink-0")}
          </a>
        </div>
      </div>

      <div class="border-t border-white/10">
        <div class="max-w-[1160px] mx-auto px-4 sm:px-6 py-4 text-center text-[11px] text-[#9fb197]">
          © 2025 Món Hay Giá Tốt. Cùng bạn khám phá những món hay mỗi ngày!
        </div>
      </div>
    </footer>`;
}

function productCardHTML(p) {
  return `
    <article class="product-card rounded-2xl p-3 flex flex-col">
      <a href="product.html?id=${p.id}" class="relative block rounded-xl bg-[#faf6ee] h-44 overflow-hidden mb-3">
        <img src="${p.image}" alt="${p.name}" class="w-full h-full object-contain p-3 img-cutout">
        ${p.highlight ? `<span class="absolute top-2.5 left-2.5 px-2.5 py-0.5 rounded-full text-[11px] font-bold ${p.badgeTone}">${p.highlight}</span>` : ""}
        <span class="absolute top-2.5 ${p.highlight ? "right-2.5" : "left-2.5"} px-2.5 py-0.5 rounded-full text-[11px] font-semibold bg-white/95 text-[#253b27] border border-[#ebe3d3]">${p.categoryLabel}</span>
      </a>
      <h3 class="text-sm font-bold leading-snug min-h-[2.5rem] mb-1">
        <a href="product.html?id=${p.id}" class="hover:text-[#e66f22] transition">${p.name}</a>
      </h3>
      <p class="text-base font-extrabold text-[#d9481e] mb-0.5">${formatMoney(p.price)}</p>
      <p class="text-xs text-[#7c857b] mb-3 truncate">${p.note}</p>
      <div class="mt-auto flex items-center gap-2">
        <a href="product.html?id=${p.id}" class="btn-orange flex-1 text-center py-2 px-3 rounded-xl text-xs font-bold">Mua ngay</a>
        <a href="${p.shopeeUrl}" target="_blank" rel="noopener noreferrer" class="btn-shopee inline-flex items-center justify-center gap-1 py-2 px-2.5 rounded-xl text-[11px] font-semibold">
          <span>Xem trên Shopee</span>
          ${svgIcon("external", "w-3 h-3")}
        </a>
      </div>
    </article>`;
}

function categoryDockHTML() {
  return `
    <section class="relative z-10 -mt-10 sm:-mt-12 max-w-[1160px] mx-auto px-4 sm:px-6">
      <div class="category-dock rounded-3xl p-3.5 sm:p-4 grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3">
        ${CATEGORIES.map(c => `
          <a href="shop.html?category=${c.slug}" class="cat-tile ${c.tileClass} rounded-2xl p-3 flex flex-col items-center justify-between text-center group">
            <div class="h-20 w-full flex items-center justify-center">
              <img src="${c.image}" alt="${c.name}" class="h-16 w-auto object-contain img-cutout group-hover:scale-105 transition">
            </div>
            <span class="mt-2 inline-flex items-center gap-1 text-xs sm:text-sm font-bold text-[#253b27]">
              <span>${c.name}</span>
              ${svgIcon("chevronRight", "w-3.5 h-3.5 text-[#7c857b]")}
            </span>
          </a>
        `).join("")}
      </div>
    </section>`;
}

function renderHomePage() {
  const featured = PRODUCTS.slice(0, 4);
  return `
    <section class="hero-section flex items-center">
      <img src="assets/images/hero-shop.png" alt="Tiệm tạp hóa Món Hay Giá Tốt" class="hero-backdrop">
      <div class="hero-scrim"></div>
      <div class="relative z-10 max-w-[1160px] w-full mx-auto px-4 sm:px-6 py-12 sm:py-16 flex flex-col md:flex-row items-start md:items-center justify-between gap-8">
        <div class="max-w-lg">
          <div class="flex items-start gap-2">
            <h1 class="font-display text-4xl sm:text-5xl lg:text-[54px] font-bold leading-tight tracking-tight text-[#27532c]">
              Món Hay <span class="text-[#e66f22]">Giá Tốt</span>
            </h1>
            ${svgIcon("doodleHeart", "w-8 h-8 -mt-1 shrink-0")}
          </div>
          <p class="mt-3 text-sm sm:text-base font-medium text-[#433528] leading-relaxed max-w-md">
            Một tiệm tạp hóa nhỏ trên Internet, nơi luôn có vài món hay ho đang chờ bạn khám phá!
          </p>
          <a href="shop.html" class="btn-hero-yellow inline-flex items-center gap-2 mt-6 px-6 py-2.5 rounded-full text-sm font-bold">
            <span>Khám phá ngay</span>
            ${svgIcon("arrowRight", "w-4 h-4")}
          </a>
        </div>

        <a href="category.html" class="wooden-sign hidden lg:block self-start -mt-4 rounded-2xl px-4 py-3 text-center max-w-[180px] ml-auto">
          <span class="block text-xs font-semibold">Ghé thăm</span>
          <span class="block font-display text-xl font-bold text-[#3f220d]">6 kệ hàng</span>
          <span class="inline-flex items-center gap-1 text-xs font-semibold">
            <span>đầy bất ngờ nhé!</span>
            ${svgIcon("heart", "w-3 h-3")}
          </span>
        </a>
      </div>
    </section>

    ${categoryDockHTML()}

    <section id="ke-ngan-sach" class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-12">
      <div class="flex flex-wrap items-center justify-between gap-4 mb-5">
        <div class="flex items-center gap-3">
          ${svgIcon("piggy", "w-8 h-8 shrink-0")}
          <div>
            <h2 class="text-xl sm:text-2xl font-extrabold tracking-tight">Kệ theo ngân sách</h2>
            <p class="text-xs text-[#7c857b]">Chọn mức giá bạn muốn, tìm ngay món hay!</p>
          </div>
        </div>
        <a href="shop.html" class="btn-pill-outline">
          <span>Xem tất cả</span>
          ${svgIcon("arrowRight", "w-3.5 h-3.5")}
        </a>
      </div>

      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <a href="shop.html?budget=50k" class="budget-card budget-50k rounded-2xl p-4 flex items-center justify-between gap-3 h-32">
          <div>
            <h3 class="text-lg font-extrabold text-[#9e3343]">Dưới 50K</h3>
            <p class="text-xs text-[#6e5256] mt-0.5">Món nhỏ, giá dễ chịu</p>
          </div>
          <img src="assets/images/prod-bunny.png" alt="Món dưới 50K" class="w-24 h-24 object-contain img-cutout shrink-0">
        </a>

        <a href="shop.html?budget=100k" class="budget-card budget-100k rounded-2xl p-4 flex items-center justify-between gap-3 h-32">
          <div>
            <h3 class="text-lg font-extrabold text-[#27532c]">Dưới 100K</h3>
            <p class="text-xs text-[#4f6753] mt-0.5">Đồ hữu ích, đáng thử</p>
          </div>
          <img src="assets/images/prod-tumbler.png" alt="Món dưới 100K" class="w-24 h-24 object-contain img-cutout shrink-0">
        </a>

        <a href="shop.html?budget=200k" class="budget-card budget-200k rounded-2xl p-4 flex items-center justify-between gap-3 h-32">
          <div>
            <h3 class="text-lg font-extrabold text-[#285a8c]">Dưới 200K</h3>
            <p class="text-xs text-[#4f6478] mt-0.5">Nhiều lựa chọn hơn</p>
          </div>
          <img src="assets/images/prod-fan.png" alt="Món dưới 200K" class="w-24 h-24 object-contain img-cutout shrink-0">
        </a>

        <a href="shop.html?budget=500k" class="budget-card budget-500k rounded-2xl p-4 flex items-center justify-between gap-3 h-32">
          <div>
            <h3 class="text-lg font-extrabold text-[#573c8e]">Dưới 500K</h3>
            <p class="text-xs text-[#615578] mt-0.5">Những món đáng đầu tư</p>
          </div>
          <img src="assets/images/prod-headphones.png" alt="Món dưới 500K" class="w-24 h-24 object-contain img-cutout shrink-0">
        </a>
      </div>
    </section>

    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-12">
      <div class="flex items-center gap-2.5 mb-5">
        ${svgIcon("starGold", "w-7 h-7 shrink-0")}
        <h2 class="text-xl sm:text-2xl font-extrabold tracking-tight">Góc khám phá theo chủ đề</h2>
      </div>

      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <a href="shop.html?theme=goc-lam-viec" class="theme-card rounded-2xl overflow-hidden flex flex-col">
          <img src="assets/images/theme-desk.png" alt="Góc làm việc dễ chịu" class="w-full h-40 object-cover">
          <div class="p-4 flex items-end justify-between gap-2">
            <div>
              <h3 class="text-sm font-extrabold">Góc làm việc dễ chịu</h3>
              <p class="text-xs text-[#7c857b] mt-0.5">Làm việc hiệu quả hơn</p>
            </div>
            ${svgIcon("arrowRight", "w-4 h-4 text-[#5c685d] shrink-0")}
          </div>
        </a>

        <a href="shop.html?theme=phong-tro" class="theme-card rounded-2xl overflow-hidden flex flex-col">
          <img src="assets/images/theme-room.png" alt="Phòng trọ có gu" class="w-full h-40 object-cover">
          <div class="p-4 flex items-end justify-between gap-2">
            <div>
              <h3 class="text-sm font-extrabold">Phòng trọ có gu</h3>
              <p class="text-xs text-[#7c857b] mt-0.5">Nhỏ mà vẫn đẹp</p>
            </div>
            ${svgIcon("arrowRight", "w-4 h-4 text-[#5c685d] shrink-0")}
          </div>
        </a>

        <a href="shop.html?theme=mon-doc-dao" class="theme-card rounded-2xl overflow-hidden flex flex-col">
          <img src="assets/images/theme-lamp.png" alt="Món gì mà hay vậy?" class="w-full h-40 object-cover">
          <div class="p-4 flex items-end justify-between gap-2">
            <div>
              <h3 class="text-sm font-extrabold">Món gì mà hay vậy?</h3>
              <p class="text-xs text-[#7c857b] mt-0.5">Những món độc đáo, thú vị</p>
            </div>
            ${svgIcon("arrowRight", "w-4 h-4 text-[#5c685d] shrink-0")}
          </div>
        </a>

        <a href="shop.html?theme=qua-tang" class="theme-card rounded-2xl overflow-hidden flex flex-col">
          <img src="assets/images/theme-gift.png" alt="Quà tặng dưới 200K" class="w-full h-40 object-cover">
          <div class="p-4 flex items-end justify-between gap-2">
            <div>
              <h3 class="text-sm font-extrabold">Quà tặng dưới 200K</h3>
              <p class="text-xs text-[#7c857b] mt-0.5">Dễ chọn, dễ thương</p>
            </div>
            ${svgIcon("arrowRight", "w-4 h-4 text-[#5c685d] shrink-0")}
          </div>
        </a>
      </div>
    </section>

    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-12">
      <div class="flex flex-wrap items-center justify-between gap-4 mb-5">
        <div class="flex items-center gap-2.5">
          ${svgIcon("flame", "w-7 h-7 shrink-0")}
          <h2 class="text-xl sm:text-2xl font-extrabold tracking-tight">Những món được tuyển chọn</h2>
        </div>
        <a href="shop.html" class="btn-pill-outline">
          <span>Xem thêm sản phẩm</span>
          ${svgIcon("arrowRight", "w-3.5 h-3.5")}
        </a>
      </div>

      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        ${featured.map(productCardHTML).join("")}
      </div>
    </section>

    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-12">
      <div class="flex flex-wrap items-center justify-between gap-4 mb-5">
        <div class="flex items-center gap-2.5">
          ${svgIcon("gift", "w-7 h-7 shrink-0")}
          <h2 class="text-xl sm:text-2xl font-extrabold tracking-tight">Những bộ sưu tập đặc biệt</h2>
        </div>
        <a href="shop.html" class="btn-pill-outline">
          <span>Xem tất cả</span>
          ${svgIcon("arrowRight", "w-3.5 h-3.5")}
        </a>
      </div>

      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <a href="shop.html?collection=mon-la" class="budget-card collection-mint rounded-2xl p-4 flex items-center justify-between gap-2 h-32">
          <div>
            <h3 class="text-base font-extrabold leading-snug text-[#253b27]">Món lạ<br>trong tiệm</h3>
            <span class="inline-flex items-center gap-1 text-xs font-semibold text-[#476149] mt-1.5">Khám phá ngay ${svgIcon("arrowRight", "w-3 h-3")}</span>
          </div>
          <img src="assets/images/col-weird.png" alt="Món lạ trong tiệm" class="w-20 h-20 object-contain img-cutout shrink-0">
        </a>

        <a href="shop.html?collection=yeu-thich" class="budget-card collection-pink rounded-2xl p-4 flex items-center justify-between gap-2 h-32">
          <div>
            <h3 class="text-base font-extrabold leading-snug text-[#7c2937]">Khách ghé tiệm<br>thích</h3>
            <span class="inline-flex items-center gap-1 text-xs font-semibold text-[#8c4b56] mt-1.5">Top sản phẩm hot ${svgIcon("arrowRight", "w-3 h-3")}</span>
          </div>
          <img src="assets/images/col-hot.png" alt="Khách ghé tiệm thích" class="w-20 h-20 object-contain img-cutout shrink-0">
        </a>

        <a href="shop.html?collection=moi-len-ke" class="budget-card collection-sky rounded-2xl p-4 flex items-center justify-between gap-2 h-32">
          <div>
            <h3 class="text-base font-extrabold leading-snug text-[#285a8c]">Mới lên kệ</h3>
            <span class="inline-flex items-center gap-1 text-xs font-semibold text-[#4f6f8f] mt-1.5">Đừng bỏ lỡ ${svgIcon("arrowRight", "w-3 h-3")}</span>
          </div>
          <img src="assets/images/col-new.png" alt="Mới lên kệ" class="w-20 h-20 object-contain img-cutout shrink-0">
        </a>

        <a href="quiz.html" class="budget-card collection-lavender rounded-2xl p-4 flex items-center justify-between gap-2 h-32">
          <div>
            <h3 class="text-base font-extrabold leading-snug text-[#573c8e]">Tiệm chọn hộ</h3>
            <span class="inline-flex items-center gap-1 text-xs font-semibold text-[#6c5b8c] mt-1.5">Gợi ý theo nhu cầu ${svgIcon("arrowRight", "w-3 h-3")}</span>
          </div>
          <img src="assets/images/col-pick.png" alt="Tiệm chọn hộ" class="w-20 h-20 object-contain img-cutout shrink-0">
        </a>
      </div>
    </section>

    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-12">
      <div class="quote-banner rounded-3xl px-6 py-6 sm:px-8 flex flex-col lg:flex-row items-center justify-between gap-6">
        <div class="flex items-start sm:items-center gap-3 max-w-xl">
          ${svgIcon("leaf", "w-7 h-7 shrink-0 mt-0.5")}
          <p class="text-sm sm:text-base italic font-medium leading-relaxed">
            “Món Hay Giá Tốt – Đi dạo một vòng, biết đâu bạn sẽ tìm được món đồ khiến cuộc sống thêm vui!”
            <span class="inline-block align-middle ml-1">${svgIcon("heart", "w-4 h-4")}</span>
          </p>
        </div>

        <div class="flex items-center gap-5 shrink-0">
          <a href="shop.html" class="inline-flex items-center gap-2 px-5 py-2.5 rounded-full bg-[#35492e] text-white text-xs sm:text-sm font-bold hover:bg-[#273921] transition">
            <span>Bắt đầu khám phá ngay</span>
            ${svgIcon("arrowRight", "w-4 h-4")}
          </a>
          <div class="hidden sm:block">
            ${svgIcon("storefront", "w-32 h-20")}
          </div>
        </div>
      </div>
    </section>`;
}

function renderShopPage() {
  const cat = params.get("category") || "all";
  const budget = params.get("budget") || "";
  const theme = params.get("theme") || "";
  const collection = params.get("collection") || "";
  const q = (params.get("q") || "").trim().toLowerCase();

  const list = PRODUCTS.filter(p => {
    if (cat !== "all" && p.category !== cat) return false;
    if (budget && p.budget !== budget) return false;
    if (theme && p.theme !== theme) return false;
    if (collection && p.collection !== collection) return false;
    if (q && !p.name.toLowerCase().includes(q) && !p.note.toLowerCase().includes(q)) return false;
    return true;
  });

  const titles = {
    "50k": "Kệ dưới 50K",
    "100k": "Kệ dưới 100K",
    "200k": "Kệ dưới 200K",
    "500k": "Kệ dưới 500K",
    "goc-lam-viec": "Góc làm việc dễ chịu",
    "phong-tro": "Phòng trọ có gu",
    "mon-doc-dao": "Món gì mà hay vậy?",
    "qua-tang": "Quà tặng dưới 200K",
    "mon-la": "Món lạ trong tiệm",
    "yeu-thich": "Khách ghé tiệm thích",
    "moi-len-ke": "Mới lên kệ"
  };

  const activeTitle = q
    ? `Kết quả cho "${params.get("q")}"`
    : titles[budget] || titles[theme] || titles[collection] || CATEGORIES.find(c => c.slug === cat)?.name || "Tất cả món hay trong tiệm";

  return `
    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-8">
      <div class="text-xs text-[#7c857b] mb-2">
        <a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> / <span>Sản phẩm</span>
      </div>
      <div class="flex flex-wrap items-end justify-between gap-4 mb-6">
        <div>
          <h1 class="font-display text-3xl sm:text-4xl font-bold text-[#27532c]">${activeTitle}</h1>
          <p class="text-sm text-[#5c685d] mt-1">Tìm thấy ${list.length} món phù hợp để bạn lựa chọn.</p>
        </div>
        <select id="shop-sort" class="surface-card rounded-xl px-3.5 py-2 text-xs font-semibold outline-none">
          <option value="default">Sắp xếp: Mặc định</option>
          <option value="asc">Giá: Thấp đến cao</option>
          <option value="desc">Giá: Cao đến thấp</option>
        </select>
      </div>

      <div class="flex flex-wrap gap-2 mb-6">
        <a href="shop.html" class="btn-pill-outline ${cat === "all" && !budget && !theme && !collection ? "!border-[#e66f22] !text-[#e66f22]" : ""}">Tất cả</a>
        ${CATEGORIES.map(c => `<a href="shop.html?category=${c.slug}" class="btn-pill-outline ${cat === c.slug ? "!border-[#e66f22] !text-[#e66f22]" : ""}">${c.name}</a>`).join("")}
      </div>

      <div id="shop-grid" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        ${list.length ? list.map(productCardHTML).join("") : `<div class="col-span-full surface-card rounded-2xl p-10 text-center"><p class="font-bold text-base">Chưa có món nào khớp bộ lọc này.</p><a href="shop.html" class="btn-orange inline-block mt-4 px-5 py-2.5 rounded-xl text-xs font-bold">Xem toàn bộ tiệm</a></div>`}
      </div>
    </section>`;
}

function renderCategoryPage() {
  return `
    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-8">
      <div class="text-xs text-[#7c857b] mb-2"><a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> / <span>Danh mục</span></div>
      <h1 class="font-display text-3xl sm:text-4xl font-bold text-[#27532c] mb-2">6 kệ hàng trong tiệm</h1>
      <p class="text-sm text-[#5c685d] mb-8">Chọn một kệ hàng để xem ngay những món nhỏ xinh phù hợp nhu cầu của bạn.</p>

      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
        ${CATEGORIES.map(c => {
          const count = PRODUCTS.filter(p => p.category === c.slug).length;
          return `
            <a href="shop.html?category=${c.slug}" class="cat-tile ${c.tileClass} rounded-3xl p-6 flex items-center justify-between gap-4 border border-[#ebe3d3]">
              <div>
                <h2 class="text-lg font-extrabold text-[#253b27]">${c.name}</h2>
                <p class="text-xs text-[#5c685d] mt-1">${count} sản phẩm đang có sẵn</p>
                <span class="inline-flex items-center gap-1 text-xs font-bold text-[#e66f22] mt-3">Ghé kệ ngay ${svgIcon("arrowRight", "w-3.5 h-3.5")}</span>
              </div>
              <img src="${c.image}" alt="${c.name}" class="w-24 h-24 object-contain img-cutout shrink-0">
            </a>`;
        }).join("")}
      </div>
    </section>`;
}

function renderProductPage() {
  const p = PRODUCTS.find(item => item.id === params.get("id")) || PRODUCTS[0];
  const related = PRODUCTS.filter(item => item.id !== p.id).slice(0, 4);
  return `
    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-8">
      <div class="text-xs text-[#7c857b] mb-6">
        <a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> /
        <a href="shop.html?category=${p.category}" class="hover:text-[#e66f22]">${p.categoryLabel}</a> /
        <span>${p.name}</span>
      </div>

      <div class="grid grid-cols-1 lg:grid-cols-12 gap-8 items-start">
        <div class="lg:col-span-6 surface-card rounded-3xl p-8 flex items-center justify-center min-h-[340px] bg-[#faf6ee]">
          <img src="${p.image}" alt="${p.name}" class="max-h-72 w-auto object-contain img-cutout">
        </div>

        <div class="lg:col-span-6 space-y-4">
          <span class="inline-block px-3 py-1 rounded-full text-xs font-bold bg-[#f4e8d2] text-[#27532c]">${p.categoryLabel}</span>
          <h1 class="text-2xl sm:text-3xl font-extrabold leading-tight">${p.name}</h1>
          <p class="text-2xl font-extrabold text-[#d9481e]">${formatMoney(p.price)}</p>
          <p class="text-sm text-[#5c685d] leading-relaxed">${p.detail}</p>

          <div class="surface-card rounded-2xl p-4 space-y-2 text-xs text-[#5c685d]">
            <p class="flex items-center gap-2">${svgIcon("check", "w-4 h-4 text-[#4c8c4a]")} Kiểm tra kỹ ngoại quan trước khi đóng gói</p>
            <p class="flex items-center gap-2">${svgIcon("check", "w-4 h-4 text-[#4c8c4a]")} Hỗ trợ đổi trả trong 7 ngày nếu có lỗi</p>
          </div>

          <div class="flex flex-wrap items-center gap-3 pt-2">
            <div class="inline-flex items-center border border-[#ebe3d3] rounded-xl bg-white overflow-hidden">
              <button type="button" data-qty-step="-1" class="px-3.5 py-2.5 text-sm font-bold hover:bg-[#f4e8d2]">-</button>
              <input id="detail-qty" type="number" min="1" value="1" class="w-12 text-center text-sm font-bold outline-none">
              <button type="button" data-qty-step="1" class="px-3.5 py-2.5 text-sm font-bold hover:bg-[#f4e8d2]">+</button>
            </div>
            <button type="button" data-add="${p.id}" class="btn-orange px-6 py-3 rounded-xl text-sm font-bold">Thêm vào giỏ hàng</button>
            <a href="${p.shopeeUrl}" target="_blank" rel="noopener noreferrer" class="btn-shopee inline-flex items-center gap-1.5 px-5 py-3 rounded-xl text-sm font-semibold">
              <span>Xem trên Shopee</span>
              ${svgIcon("external", "w-4 h-4")}
            </a>
          </div>
        </div>
      </div>

      <div class="pt-12">
        <h2 class="text-xl font-extrabold mb-5">Món hay khác trong tiệm</h2>
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          ${related.map(productCardHTML).join("")}
        </div>
      </div>
    </section>`;
}

function renderPostsPage() {
  return `
    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-8">
      <div class="text-xs text-[#7c857b] mb-2"><a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> / <span>Bài viết</span></div>
      <h1 class="font-display text-3xl sm:text-4xl font-bold text-[#27532c] mb-2">Góc bài viết &amp; gợi ý chọn đồ</h1>
      <p class="text-sm text-[#5c685d] mb-8">Những ghi chép nhỏ giúp bạn chọn đúng món, gọn góc nhà và tiết kiệm hơn.</p>

      <div class="grid grid-cols-1 md:grid-cols-3 gap-5">
        ${POSTS.map(post => `
          <article class="theme-card rounded-2xl overflow-hidden flex flex-col">
            <img src="${post.image}" alt="${post.title}" class="w-full h-48 object-cover">
            <div class="p-5 flex-1 flex flex-col">
              <span class="text-[11px] font-bold uppercase tracking-wide text-[#e66f22]">${post.tag}</span>
              <h2 class="text-base font-extrabold mt-1.5 mb-2 leading-snug">${post.title}</h2>
              <p class="text-xs text-[#5c685d] leading-relaxed mb-4">${post.excerpt}</p>
              <a href="shop.html" class="mt-auto inline-flex items-center gap-1 text-xs font-bold text-[#27532c] hover:text-[#e66f22]">Xem món gợi ý ${svgIcon("arrowRight", "w-3.5 h-3.5")}</a>
            </div>
          </article>
        `).join("")}
      </div>
    </section>`;
}

function renderQuizPage() {
  return `
    <section class="max-w-[820px] mx-auto px-4 sm:px-6 pt-8">
      <div class="text-xs text-[#7c857b] mb-2"><a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> / <span>Trắc nghiệm</span></div>
      <div class="surface-card rounded-3xl p-6 sm:p-8">
        <div class="flex items-center gap-2.5 mb-2">
          ${svgIcon("starGold", "w-7 h-7")}
          <h1 class="font-display text-3xl font-bold text-[#27532c]">Tiệm chọn hộ bạn nhé!</h1>
        </div>
        <p class="text-sm text-[#5c685d] mb-6">Chọn nhanh nhu cầu và ngân sách, tiệm sẽ gợi ý món phù hợp nhất ngay bên dưới.</p>

        <form id="quiz-form" class="space-y-5">
          <div>
            <p class="text-sm font-bold mb-2.5">1. Bạn đang muốn làm mới góc nào?</p>
            <div class="grid grid-cols-2 sm:grid-cols-4 gap-2.5">
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="theme" value="goc-lam-viec" checked> Góc làm việc</label>
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="theme" value="phong-tro"> Phòng trọ / Bếp</label>
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="theme" value="mon-doc-dao"> Đồ độc đáo</label>
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="theme" value="qua-tang"> Quà tặng</label>
            </div>
          </div>

          <div>
            <p class="text-sm font-bold mb-2.5">2. Ngân sách dự kiến?</p>
            <div class="grid grid-cols-2 sm:grid-cols-4 gap-2.5">
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="maxPrice" value="50000"> Dưới 50K</label>
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="maxPrice" value="100000"> Dưới 100K</label>
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="maxPrice" value="200000" checked> Dưới 200K</label>
              <label class="surface-card rounded-xl p-3 text-xs font-semibold cursor-pointer flex items-center gap-2"><input type="radio" name="maxPrice" value="1000000"> Thoải mái</label>
            </div>
          </div>

          <button type="submit" class="btn-orange px-6 py-3 rounded-xl text-sm font-bold">Xem gợi ý từ tiệm</button>
        </form>

        <div id="quiz-result" class="mt-8 grid grid-cols-1 sm:grid-cols-2 gap-4"></div>
      </div>
    </section>`;
}

function renderAboutPage() {
  return `
    <section class="max-w-[960px] mx-auto px-4 sm:px-6 pt-8 space-y-8">
      <div>
        <div class="text-xs text-[#7c857b] mb-2"><a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> / <span>Về chúng tôi</span></div>
        <h1 class="font-display text-3xl sm:text-4xl font-bold text-[#27532c]">Một tiệm tạp hóa nhỏ trên Internet</h1>
        <p class="text-sm text-[#5c685d] mt-2 max-w-2xl leading-relaxed">
          Món Hay Giá Tốt tổng hợp những món đồ gia dụng, ăn vặt, đồ bếp và quà tặng nhỏ xinh với mức giá dễ chịu, giúp bạn tìm nhanh thứ mình cần mà không phải lướt hàng giờ.
        </p>
      </div>

      <div id="lien-he" class="surface-card rounded-3xl p-6 sm:p-8 grid grid-cols-1 md:grid-cols-2 gap-6">
        <div class="space-y-2 text-sm">
          <h2 class="text-lg font-extrabold">Thông tin liên hệ</h2>
          <p class="text-[#5c685d]">Email: hello@monhaygiatot.vn</p>
          <p class="text-[#5c685d]">Giờ phản hồi: 8:30 – 21:00 mỗi ngày</p>
          <p class="text-[#5c685d]">Địa chỉ: Quận Bình Thạnh, TP. Hồ Chí Minh</p>
        </div>
        <form id="contact-form" class="space-y-3">
          <input type="text" required placeholder="Tên của bạn" class="w-full surface-card rounded-xl px-3.5 py-2.5 text-sm outline-none">
          <input type="email" required placeholder="Email liên hệ" class="w-full surface-card rounded-xl px-3.5 py-2.5 text-sm outline-none">
          <textarea rows="3" required placeholder="Lời nhắn gửi tiệm..." class="w-full surface-card rounded-xl px-3.5 py-2.5 text-sm outline-none"></textarea>
          <button type="submit" class="btn-orange px-5 py-2.5 rounded-xl text-xs font-bold">Gửi lời nhắn</button>
        </form>
      </div>
    </section>`;
}

function renderCartPage() {
  const subtotal = cart.reduce((sum, item) => sum + (PRODUCTS.find(p => p.id === item.id)?.price || 0) * item.qty, 0);
  const shipping = subtotal === 0 || subtotal >= 300000 ? 0 : 25000;
  return `
    <section class="max-w-[1160px] mx-auto px-4 sm:px-6 pt-8">
      <div class="text-xs text-[#7c857b] mb-2"><a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> / <span>Giỏ hàng</span></div>
      <h1 class="font-display text-3xl font-bold text-[#27532c] mb-6">Giỏ hàng của bạn</h1>

      <div class="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        <div class="lg:col-span-8 surface-card rounded-3xl p-5">
          ${cart.length ? cart.map(item => {
            const p = PRODUCTS.find(x => x.id === item.id);
            if (!p) return "";
            return `
              <div class="flex flex-wrap sm:flex-nowrap items-center justify-between gap-4 py-4 border-b border-[#ebe3d3] last:border-b-0">
                <div class="flex items-center gap-3.5">
                  <img src="${p.image}" alt="${p.name}" class="w-16 h-16 rounded-xl bg-[#faf6ee] object-contain p-1.5 img-cutout">
                  <div>
                    <a href="product.html?id=${p.id}" class="text-sm font-bold hover:text-[#e66f22]">${p.name}</a>
                    <p class="text-sm font-extrabold text-[#d9481e] mt-0.5">${formatMoney(p.price)}</p>
                  </div>
                </div>
                <div class="flex items-center gap-3">
                  <div class="inline-flex items-center border border-[#ebe3d3] rounded-xl overflow-hidden">
                    <button type="button" data-cart-step="${p.id}|-1" class="px-3 py-1.5 text-xs font-bold hover:bg-[#f4e8d2]">-</button>
                    <span class="px-3 text-xs font-bold">${item.qty}</span>
                    <button type="button" data-cart-step="${p.id}|1" class="px-3 py-1.5 text-xs font-bold hover:bg-[#f4e8d2]">+</button>
                  </div>
                  <button type="button" data-remove="${p.id}" class="text-xs font-semibold text-[#7c857b] hover:text-[#d9481e]">Xóa</button>
                </div>
              </div>`;
          }).join("") : `<div class="py-10 text-center"><p class="text-sm font-semibold mb-4">Giỏ hàng đang trống.</p><a href="shop.html" class="btn-orange inline-block px-5 py-2.5 rounded-xl text-xs font-bold">Đi dạo một vòng</a></div>`}
        </div>

        <aside class="lg:col-span-4 surface-card rounded-3xl p-5 space-y-3">
          <h2 class="text-base font-extrabold">Tóm tắt đơn hàng</h2>
          <div class="flex justify-between text-xs"><span>Tạm tính</span><strong>${formatMoney(subtotal)}</strong></div>
          <div class="flex justify-between text-xs"><span>Phí giao hàng</span><strong>${shipping ? formatMoney(shipping) : "Miễn phí"}</strong></div>
          <div class="flex justify-between text-sm font-extrabold border-t border-[#ebe3d3] pt-3"><span>Tổng cộng</span><span class="text-[#d9481e]">${formatMoney(subtotal + shipping)}</span></div>
          <a href="checkout.html" class="btn-orange block text-center py-3 rounded-xl text-xs font-bold mt-2">Tiến hành đặt hàng</a>
        </aside>
      </div>
    </section>`;
}

function renderCheckoutPage() {
  const subtotal = cart.reduce((sum, item) => sum + (PRODUCTS.find(p => p.id === item.id)?.price || 0) * item.qty, 0);
  const shipping = subtotal === 0 || subtotal >= 300000 ? 0 : 25000;
  return `
    <section class="max-w-[960px] mx-auto px-4 sm:px-6 pt-8">
      <div class="text-xs text-[#7c857b] mb-2"><a href="index.html" class="hover:text-[#e66f22]">Trang chủ</a> / <a href="cart.html" class="hover:text-[#e66f22]">Giỏ hàng</a> / <span>Thanh toán</span></div>
      <h1 class="font-display text-3xl font-bold text-[#27532c] mb-6">Thông tin đặt hàng</h1>
      <div class="grid grid-cols-1 md:grid-cols-12 gap-6 items-start">
        <form id="checkout-form" class="md:col-span-7 surface-card rounded-3xl p-6 space-y-4">
          <input type="text" required placeholder="Họ và tên người nhận" class="w-full surface-card rounded-xl px-3.5 py-2.5 text-sm outline-none">
          <input type="tel" required placeholder="Số điện thoại" class="w-full surface-card rounded-xl px-3.5 py-2.5 text-sm outline-none">
          <input type="text" required placeholder="Địa chỉ nhận hàng" class="w-full surface-card rounded-xl px-3.5 py-2.5 text-sm outline-none">
          <button type="submit" class="btn-orange w-full py-3 rounded-xl text-sm font-bold">Xác nhận đặt hàng (${formatMoney(subtotal + shipping)})</button>
        </form>
        <aside class="md:col-span-5 surface-card rounded-3xl p-5 space-y-2.5 text-xs">
          <h2 class="text-sm font-extrabold mb-2">Đơn hàng (${cart.reduce((n, i) => n + i.qty, 0)} món)</h2>
          ${cart.map(item => {
            const p = PRODUCTS.find(x => x.id === item.id);
            return p ? `<div class="flex justify-between gap-2"><span>${item.qty} × ${p.name}</span><strong>${formatMoney(p.price * item.qty)}</strong></div>` : "";
          }).join("") || "<p class='text-[#7c857b]'>Chưa có sản phẩm trong giỏ.</p>"}
          <div class="flex justify-between text-sm font-extrabold border-t border-[#ebe3d3] pt-3"><span>Tổng thanh toán</span><span class="text-[#d9481e]">${formatMoney(subtotal + shipping)}</span></div>
        </aside>
      </div>
    </section>`;
}

function renderApp() {
  const map = {
    home: renderHomePage,
    shop: renderShopPage,
    category: renderCategoryPage,
    product: renderProductPage,
    posts: renderPostsPage,
    quiz: renderQuizPage,
    about: renderAboutPage,
    cart: renderCartPage,
    checkout: renderCheckoutPage,
    account: renderAboutPage
  };
  document.querySelector("#app").innerHTML = (map[page] || renderHomePage)();
}

function saveCart() {
  localStorage.setItem("mhgt-cart", JSON.stringify(cart));
  document.querySelectorAll("[data-cart-count]").forEach(el => {
    el.textContent = cart.reduce((n, item) => n + item.qty, 0);
  });
}

function showToast(msg) {
  let el = document.querySelector(".toast-notice");
  if (!el) {
    el = document.createElement("div");
    el.className = "toast-notice";
    document.body.appendChild(el);
  }
  el.textContent = msg;
  el.classList.add("is-visible");
  clearTimeout(window._toastTimer);
  window._toastTimer = setTimeout(() => el.classList.remove("is-visible"), 2200);
}

const savedTheme = localStorage.getItem("mhgt-theme") || "light";
if (savedTheme === "dark") document.documentElement.setAttribute("data-theme", "dark");

renderHeader();
renderApp();
renderFooter();

document.addEventListener("click", e => {
  const themeBtn = e.target.closest("#theme-toggle");
  if (themeBtn) {
    const isDark = document.documentElement.getAttribute("data-theme") === "dark";
    document.documentElement.setAttribute("data-theme", isDark ? "light" : "dark");
    localStorage.setItem("mhgt-theme", isDark ? "light" : "dark");
    return;
  }

  const mobileBtn = e.target.closest("#mobile-nav-btn");
  if (mobileBtn) {
    document.querySelector("#mobile-nav").classList.toggle("hidden");
    return;
  }

  const qtyBtn = e.target.closest("[data-qty-step]");
  if (qtyBtn) {
    const input = document.querySelector("#detail-qty");
    input.value = Math.max(1, Number(input.value || 1) + Number(qtyBtn.dataset.qtyStep));
    return;
  }

  const addBtn = e.target.closest("[data-add]");
  if (addBtn) {
    const qty = Math.max(1, Number(document.querySelector("#detail-qty")?.value || 1));
    const existing = cart.find(i => i.id === addBtn.dataset.add);
    if (existing) existing.qty += qty;
    else cart.push({ id: addBtn.dataset.add, qty });
    saveCart();
    showToast("Đã thêm vào giỏ hàng");
    return;
  }

  const cartStep = e.target.closest("[data-cart-step]");
  if (cartStep) {
    const [id, delta] = cartStep.dataset.cartStep.split("|");
    const item = cart.find(i => i.id === id);
    if (item) {
      item.qty += Number(delta);
      if (item.qty <= 0) cart = cart.filter(i => i.id !== id);
      saveCart();
      renderApp();
    }
    return;
  }

  const removeBtn = e.target.closest("[data-remove]");
  if (removeBtn) {
    cart = cart.filter(i => i.id !== removeBtn.dataset.remove);
    saveCart();
    renderApp();
  }
});

document.addEventListener("change", e => {
  if (e.target.id === "shop-sort") {
    const grid = document.querySelector("#shop-grid");
    const cat = params.get("category") || "all";
    const list = PRODUCTS.filter(p => cat === "all" || p.category === cat);
    if (e.target.value === "asc") list.sort((a, b) => a.price - b.price);
    if (e.target.value === "desc") list.sort((a, b) => b.price - a.price);
    grid.innerHTML = list.map(productCardHTML).join("");
  }
});

document.addEventListener("submit", e => {
  if (e.target.id === "header-search-form" || e.target.id === "mobile-search-form") {
    e.preventDefault();
    const q = e.target.querySelector("input[name='q']").value.trim();
    window.location.href = q ? `shop.html?q=${encodeURIComponent(q)}` : "shop.html";
  }

  if (e.target.id === "quiz-form") {
    e.preventDefault();
    const theme = e.target.querySelector("input[name='theme']:checked").value;
    const maxPrice = Number(e.target.querySelector("input[name='maxPrice']:checked").value);
    let matches = PRODUCTS.filter(p => p.theme === theme && p.price <= maxPrice);
    if (!matches.length) matches = PRODUCTS.filter(p => p.price <= maxPrice).slice(0, 2);
    document.querySelector("#quiz-result").innerHTML = matches.map(productCardHTML).join("");
  }

  if (e.target.id === "checkout-form") {
    e.preventDefault();
    if (!cart.length) return showToast("Giỏ hàng đang trống");
    cart = [];
    saveCart();
    document.querySelector("#app").innerHTML = `
      <section class="max-w-lg mx-auto px-4 py-16 text-center">
        <div class="surface-card rounded-3xl p-8">
          <h1 class="font-display text-3xl font-bold text-[#27532c]">Đặt hàng thành công!</h1>
          <p class="text-sm text-[#5c685d] mt-2">Cảm ơn bạn đã ghé tiệm Món Hay Giá Tốt.</p>
          <a href="shop.html" class="btn-orange inline-block mt-6 px-6 py-3 rounded-xl text-xs font-bold">Tiếp tục khám phá</a>
        </div>
      </section>`;
  }

  if (e.target.id === "contact-form") {
    e.preventDefault();
    e.target.reset();
    showToast("Đã gửi lời nhắn tới tiệm");
  }
});
