using Model;

namespace DAL.interfaces
{
    public interface IBanDAL
    {
        List<BanModel> Search(TimKiemBanModel m);
        BanModel? GetById(int maBan);
        int Create(BanModel m);
        void Update(BanModel m);
        void UpdateTrangThai(int maBan, string trangThai);
    }
}
