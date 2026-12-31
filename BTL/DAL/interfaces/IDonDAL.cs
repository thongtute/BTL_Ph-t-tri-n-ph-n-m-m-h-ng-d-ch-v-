using Model;

namespace DAL.interfaces
{
    public interface IDonDAL
    {
        List<BanSoDoModel> GetSoDo(int? maKV);
        // Đơn kèm bàn gộp, các dòng món, tuỳ chọn và tạm tính
        DonModel? GetById(int maDon);
        DonModel? GetByBan(int maBan);
        List<DonModel> GetMangDi();
        List<DonModel> GetGop(int maDon);
        int Create(DonModel m);
        void Update(DonModel m);
        ChiTietDonModel? GetDong(int maCTDon);
        int CreateDong(ChiTietDonModel m);
        void UpdateDong(ChiTietDonModel m);
        void DeleteDong(int maCTDon);
        void CreateTuyChon(int maCTDon, int maTuyChon, int soLuong, decimal giaTai);
        int CreatePhieuBep(int maDon, int maNV);
        List<BienDongModel> GetBienDong(int maCTDon);
        List<DongBepModel> GetBep(bool lichSu);
        List<DonModel> SearchGiaoHang(TimKiemGiaoHangModel m);
        void UpdateGiaoHang(int maDon, string diaChi, string? ghiChu);
        void UpdateShipper(GiaoShipperModel m);
    }
}
