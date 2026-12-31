using Model;

namespace BLL.interfaces
{
    public interface IThongBaoBLL
    {
        List<ThongBaoModel> GetList(int maNV, bool chuaDoc);
        void DaDoc(int maNV, int? maTB);
        void GuiVaiTro(string[] vaiTro, string loai, string noiDung, int? maDoiTuong = null);
        void GuiNhanVien(int maNV, string loai, string noiDung, int? maDoiTuong = null);
    }
}
