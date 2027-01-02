using Model;

namespace DAL.interfaces
{
    public partial interface ICauHinhDAL
    {
        CauHinhModel Get();
        void Update(CauHinhModel m);
    }
}
