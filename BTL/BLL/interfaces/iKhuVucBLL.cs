using Model;

namespace BLL.interfaces
{
    public interface IKhuVucBLL
    {
        ResponseModel Search(TimKiemKhuVucModel model);
        KhuVucModel GetById(int maKV);
        KhuVucModel Create(KhuVucModel model);
        KhuVucModel Update(KhuVucModel model);
        void Delete(int maKV);
    }
}
