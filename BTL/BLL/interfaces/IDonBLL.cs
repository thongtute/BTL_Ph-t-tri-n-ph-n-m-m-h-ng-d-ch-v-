using Model;

namespace BLL.interfaces
{
    public interface IDonBLL
    {
        List<BanSoDoModel> GetSoDo(int? maKV);
        DonModel GetById(int maDon);
        DonModel GetByBan(int maBan);
        List<DonModel> GetMangDi();
        DonModel MoBan(MoBanModel model, int maNV);
        DonModel TaoMangDi(MangDiModel model, int maNV);
        void DaDon(int maBan);
        TamTinhModel TamTinh(int maDon);
        void Huy(HuyDonModel model, int maNV);
        DonModel ChuyenBan(ChuyenBanModel model, int maNV);
        DonModel GopBan(GopBanModel model, int maNV);
        DonModel TachBan(TachBanModel model, int maNV);
    }

    public interface IGoiMonBLL
    {
        ResponseModel ThucDon(TimKiemMonModel model);
        MonGoiModel ChiTietMon(int maMon);
        DonModel ThemMon(ThemMonModel model);
        DonModel SuaMon(SuaMonModel model);
        DonModel XoaMon(int maCTDon, int maNV);
        ChiTietDonModel TinhTien(CanModel model);
        DonModel Can(CanModel model, int maNV);
        DonModel GuiBep(int maDon, int maNV);
        // Gửi các món chưa gửi, dùng khi thanh toán đơn mang đi và khi gửi bếp đơn giao hàng
        int GuiMonChoBep(DonModel don, int maNV);
        DonModel HuyMon(HuyMonModel model, int maNV);
        DonModel RaMon(int maCTDon);
    }

    public interface IGiaoHangBLL
    {
        ResponseModel Search(TimKiemGiaoHangModel model);
        DonModel GetById(int maDon);
        DonModel Create(TaoGiaoHangModel model, int maNV);
        DonModel GuiBep(int maDon, int maNV);
        DonModel GiaoShipper(GiaoShipperModel model);
        DonModel HoanThanh(int maDon);
        DonModel Huy(HuyDonModel model, int maNV);
    }
}
