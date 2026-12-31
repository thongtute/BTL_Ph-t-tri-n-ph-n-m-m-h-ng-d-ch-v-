namespace BLL.interfaces
{
    // Đẩy sự kiện tới các thiết bị đang mở. BLL chỉ biết giao diện này, phần SignalR nằm ở tầng API.
    // Nếu gọi trong giao dịch thì chỉ gửi sau khi giao dịch lưu thành công.
    public interface IRealtime
    {
        void GuiTatCa(string suKien, object? duLieu = null);
        void GuiNhanVien(IEnumerable<int> maNV, string suKien, object? duLieu = null);
    }

    public static class SuKien
    {
        public const string BanThayDoi = "BanThayDoi", BepThayDoi = "BepThayDoi", MonHuy = "MonHuy",
            MonThayDoi = "MonThayDoi", ThongBao = "ThongBao";
    }
}
