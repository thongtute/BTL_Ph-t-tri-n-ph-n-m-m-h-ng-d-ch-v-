namespace BLL.Common
{
    // Giá trị trạng thái đúng như ràng buộc CHECK trong CSDL
    public static class TrangThaiKhuVuc { public const string DangDung = "Đang dùng", NgungDung = "Ngưng dùng"; }

    public static class TrangThaiBan
    {
        public const string Trong = "Trống", DaDat = "Đã đặt", DangPhucVu = "Đang phục vụ",
            ChoThanhToan = "Chờ thanh toán", CanDon = "Cần dọn", NgungDung = "Ngưng dùng";
    }
}
