using BLL.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    public class ThongBaoBLL : IThongBaoBLL
    {
        private readonly IThongBaoDAL _res;
        private readonly IRealtime _realtime;
        public ThongBaoBLL(IThongBaoDAL res, IRealtime realtime)
        {
            _res = res;
            _realtime = realtime;
        }

        public List<ThongBaoModel> GetList(int maNV, bool chuaDoc) => _res.GetList(maNV, chuaDoc);

        public void DaDoc(int maNV, int? maTB) => _res.DaDoc(maNV, maTB);

        public void GuiVaiTro(string[] vaiTro, string loai, string noiDung, int? maDoiTuong = null)
        {
            var nguoiNhan = _res.CreateTheoVaiTro(vaiTro, loai, noiDung, maDoiTuong);
            _realtime.GuiNhanVien(nguoiNhan, SuKien.ThongBao, new { loai, noiDung, maDoiTuong });
        }

        public void GuiNhanVien(int maNV, string loai, string noiDung, int? maDoiTuong = null)
        {
            _res.Create(maNV, loai, noiDung, maDoiTuong);
            _realtime.GuiNhanVien([maNV], SuKien.ThongBao, new { loai, noiDung, maDoiTuong });
        }
    }
}
