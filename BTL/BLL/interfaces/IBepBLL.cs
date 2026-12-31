using Model;

namespace BLL.interfaces
{
    public interface IBepBLL
    {
        List<PhieuBepModel> GetList(bool lichSu);
        void DoiTrangThai(TrangThaiMonModel model);
        void DaXemHuy(int maCTDon);
        void BaoHet(BaoHetModel model);
    }
}
