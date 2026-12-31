using Model;

namespace BLL.interfaces
{
    public interface IDatBanBLL
    {
        ResponseModel Search(TimKiemDatBanModel model);
        PhieuDatBanModel GetById(int maPDB);
        List<BanModel> GoiYBan(DateTime thoiGianDen, int soKhach);
        PhieuDatBanModel Create(PhieuDatBanModel model, int maNV);
        PhieuDatBanModel Update(PhieuDatBanModel model);
        void Huy(HuyDatBanModel model, int maNV);
        DonModel CheckIn(CheckInModel model, int maNV);
        // Chạy định kỳ: đánh dấu no-show và chuyển bàn Trống / Đã đặt
        void XuLyTuDong();
    }
}
