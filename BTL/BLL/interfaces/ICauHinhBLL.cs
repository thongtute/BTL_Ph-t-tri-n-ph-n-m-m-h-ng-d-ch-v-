using Model;

namespace BLL.interfaces
{
    public partial interface ICauHinhBLL
    {
        CauHinhModel Get();
        CauHinhModel Update(CauHinhModel model);
    }
}
