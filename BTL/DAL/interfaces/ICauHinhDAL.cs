using Model;

namespace DAL.interfaces
{
    public interface ICauHinhDAL
    {
        CauHinhModel Get();
        void Update(CauHinhModel m);
    }
}
