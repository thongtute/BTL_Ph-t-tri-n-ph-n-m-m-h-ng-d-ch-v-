using Model;

namespace DAL.interfaces
{
    public interface IKhuVucDAL
    {
        List<KhuVucModel> Search(TimKiemKhuVucModel m);
        KhuVucModel? GetById(int maKV);
        int Create(KhuVucModel m);
        void Update(KhuVucModel m);
        int DemBanDangPhucVu(int maKV);
    }
}
