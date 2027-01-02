using Model;

namespace BLL.Common
{
    // Danh sách quyền cố định theo màn hình và hành động (NV-HT-02).
    // Admin chỉ gán các quyền này cho vai trò, không tạo quyền mới.
    // Phân quyền và cấp lại mật khẩu không nằm ở đây vì chỉ Admin được làm.
    public static class DanhMucQuyen
    {
        public static class ManHinh
        {
            public const string CauHinh = "CauHinh";
            public const string KhuVucBan = "KhuVucBan";
            public const string Menu = "Menu";
            public const string GiaThoiGia = "GiaThoiGia";
            public const string Voucher = "Voucher";
            public const string DatBan = "DatBan";
            public const string GoiMon = "GoiMon";
            public const string ChuyenGopBan = "ChuyenGopBan";
            public const string ThanhToan = "ThanhToan";
            public const string CaThuNgan = "CaThuNgan";
            public const string Bep = "Bep";
            public const string GiaoHang = "GiaoHang";
            public const string NhapKho = "NhapKho";
            public const string HaoHut = "HaoHut";
            public const string HuyKho = "HuyKho";
            public const string KiemKe = "KiemKe";
            public const string NhanVien = "NhanVien";
            public const string BaoCaoDoanhThu = "BaoCaoDoanhThu";
            public const string BaoCaoKho = "BaoCaoKho";
            public const string NhatKy = "NhatKy";
        }

        public static class HanhDong
        {
            public const string Xem = "Xem";
            public const string Them = "Them";
            public const string Sua = "Sua";
            public const string Xoa = "Xoa";
            public const string Duyet = "Duyet";
        }

        private static readonly string[] XemThemSuaXoa =
            [HanhDong.Xem, HanhDong.Them, HanhDong.Sua, HanhDong.Xoa];

        public static readonly IReadOnlyList<ManHinhModel> TatCa =
        [
            Tao(ManHinh.CauHinh, "Cấu hình hệ thống", HanhDong.Xem, HanhDong.Sua),
            Tao(ManHinh.KhuVucBan, "Khu vực, bàn", XemThemSuaXoa),
            Tao(ManHinh.Menu, "Menu, tuỳ chọn, combo, công thức", XemThemSuaXoa),
            Tao(ManHinh.GiaThoiGia, "Giá thời giá", HanhDong.Xem, HanhDong.Them, HanhDong.Sua),
            Tao(ManHinh.Voucher, "Voucher", XemThemSuaXoa),
            Tao(ManHinh.DatBan, "Đặt bàn, check-in", XemThemSuaXoa),
            Tao(ManHinh.GoiMon, "Mở bàn, gọi món, cân, hủy món và đơn", XemThemSuaXoa),
            Tao(ManHinh.ChuyenGopBan, "Chuyển, gộp, tách bàn", HanhDong.Sua),
            Tao(ManHinh.ThanhToan, "Thanh toán (Xoá = hủy hoá đơn)", XemThemSuaXoa),
            Tao(ManHinh.CaThuNgan, "Ca thu ngân, thu chi", HanhDong.Xem, HanhDong.Them, HanhDong.Sua),
            Tao(ManHinh.Bep, "Phiếu bếp, báo hết món", HanhDong.Xem, HanhDong.Sua),
            Tao(ManHinh.GiaoHang, "Đơn giao hàng", XemThemSuaXoa),
            Tao(ManHinh.NhapKho, "Nhập kho, nhà cung cấp", XemThemSuaXoa),
            Tao(ManHinh.HaoHut, "Phiếu hao hụt (Thêm = đề xuất)", HanhDong.Xem, HanhDong.Them, HanhDong.Duyet),
            Tao(ManHinh.HuyKho, "Hủy nguyên liệu chính, đồ uống", HanhDong.Xem, HanhDong.Them),
            Tao(ManHinh.KiemKe, "Kiểm kê (Duyệt = sửa phiếu đã chốt)", HanhDong.Xem, HanhDong.Them, HanhDong.Sua, HanhDong.Duyet),
            Tao(ManHinh.NhanVien, "Nhân viên, lịch làm", XemThemSuaXoa),
            Tao(ManHinh.BaoCaoDoanhThu, "Báo cáo doanh thu, bán hàng, kiểm soát", HanhDong.Xem),
            Tao(ManHinh.BaoCaoKho, "Báo cáo kho", HanhDong.Xem),
            Tao(ManHinh.NhatKy, "Nhật ký thao tác", HanhDong.Xem)
        ];

        private static ManHinhModel Tao(string manHinh, string ten, params string[] hanhDong) =>
            new() { ManHinh = manHinh, Ten = ten, HanhDong = hanhDong };
    }
}
