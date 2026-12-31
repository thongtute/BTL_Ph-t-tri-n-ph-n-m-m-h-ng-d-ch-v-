namespace BLL.Common
{
    // Giá trị trạng thái đúng như ràng buộc CHECK trong CSDL
    public static class TrangThaiKhuVuc { public const string DangDung = "Đang dùng", NgungDung = "Ngưng dùng"; }

    public static class TrangThaiBan
    {
        public const string Trong = "Trống", DaDat = "Đã đặt", DangPhucVu = "Đang phục vụ",
            ChoThanhToan = "Chờ thanh toán", CanDon = "Cần dọn", NgungDung = "Ngưng dùng";
    }

    public static class TrangThaiMon { public const string DangBan = "Đang bán", TamNgung = "Tạm ngưng", Het = "Hết", DaXoa = "Đã xoá"; }

    public static class KieuGia { public const string CoDinh = "Cố định", TheoCan = "Theo cân", Combo = "Combo"; }

    public static class LoaiNhomTuyChon { public const string CheBien = "Cách chế biến", Topping = "Topping", MonCombo = "Món combo"; }

    public static class LoaiMatHang { public const string HaiSan = "Hải sản sống", NguyenLieu = "Nguyên liệu chính", DoUong = "Đồ uống"; }
}

namespace BLL.Common
{
    public static class TrangThaiDon
    {
        public const string DangAn = "Đang ăn", ChoThanhToan = "Chờ thanh toán", DaHuy = "Đã hủy", DaGop = "Đã gộp",
            DaChot = "Đã chốt", HoanThanh = "Hoàn thành";
        // Đơn giao hàng
        public const string MoiNhan = "Mới nhận", DangLam = "Đang làm", ChoShipper = "Chờ shipper", ShipperDaLay = "Shipper đã lấy";
    }

    public static class TrangThaiDong
    {
        public const string ChoCan = "Chờ cân", ChuaGui = "Chưa gửi", Cho = "Chờ", DangLam = "Đang làm",
            Xong = "Xong", DaRaMon = "Đã ra món", DaHuy = "Đã hủy";

        // Thứ tự tiến trình, dùng để suy ra trạng thái của dòng combo từ các món con
        private static readonly string[] ThuTu = [ChoCan, ChuaGui, Cho, DangLam, Xong, DaRaMon];
        public static int Bac(string trangThai) => Array.IndexOf(ThuTu, trangThai);
    }

    public static class LoaiDon { public const string TaiQuan = "Tại quán", MangDi = "Mang đi", GiaoHang = "Giao hàng"; }

    public static class TrangThaiCa { public const string DangMo = "Đang mở", DaChot = "Đã chốt"; }

    public static class TrangThaiHoaDon { public const string DaThanhToan = "Đã thanh toán", DaHuy = "Đã hủy"; }

    public static class PhuongThucThanhToan
    {
        public const string TienMat = "Tiền mặt";
        public static readonly string[] TatCa = [TienMat, "Chuyển khoản", "QR"];
    }

    public static class VaiTroThongBao
    {
        public static readonly string[] QuanLy = ["Quản lý", "Admin"];
        public static readonly string[] ThuNganQuanLy = ["Thu ngân", "Quản lý", "Admin"];
        public static readonly string[] PhucVuThuNgan = ["Phục vụ", "Thu ngân"];
    }
}
