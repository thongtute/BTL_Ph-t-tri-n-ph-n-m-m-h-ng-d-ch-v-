using Model;

namespace BLL.interfaces
{
    // Trừ và hoàn kho tự động theo dòng món. Chỉ được gọi bên trong giao dịch của nghiệp vụ khác.
    public interface IKhoBLL
    {
        // Kiểm tra đủ nguyên liệu trước khi cho gọi món
        void KiemTraDu(MonModel mon, IEnumerable<ChiTietTuyChonModel> tuyChon, int soPhan);
        // Ghi SALE theo công thức món và topping
        void XuatNguyenLieu(ChiTietDonModel dong, int maNV);
        // Ghi SALE theo số cân
        void XuatHaiSan(int maCTDon, int maMatHang, int soGram, int soCon, int maNV);
        void DieuChinhHaiSan(int maCTDon, int maMatHang, int gramThem, int conThem, int maNV);
        // Hoàn lại những gì dòng món đã xuất; daCheBien = true thì ghi tiếp WASTE
        void HoanKho(int maCTDon, bool daCheBien, int maNV);
        // Chia phần đã xuất của một dòng cho dòng mới tách ra, tồn kho không đổi
        void ChiaBienDong(int maCTDonCu, int maCTDonMoi, decimal tyLe, int maNV);
        void CanhBaoTon(int maMatHang);
    }
}
