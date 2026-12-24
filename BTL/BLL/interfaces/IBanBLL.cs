using Model;

namespace BLL.interfaces
{
    public interface IBanBLL
    {
        ResponseModel Search(TimKiemBanModel model);
        BanModel GetById(int maBan);
        BanModel Create(BanModel model);
        BanModel Update(BanModel model);
        void Delete(int maBan);
    }
}
