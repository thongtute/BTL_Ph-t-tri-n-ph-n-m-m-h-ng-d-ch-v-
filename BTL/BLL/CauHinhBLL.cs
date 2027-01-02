using BLL.Common;
using BLL.interfaces;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    public partial class CauHinhBLL : ICauHinhBLL
    {
        private readonly ICauHinhDAL _res;
        public CauHinhBLL(ICauHinhDAL res) => _res = res;

        public CauHinhModel Get() => _res.Get();

        public CauHinhModel Update(CauHinhModel model)
        {
            model.MaCauHinh = _res.Get().MaCauHinh;
            _res.Update(model);
            return _res.Get();
        }
    }
}
