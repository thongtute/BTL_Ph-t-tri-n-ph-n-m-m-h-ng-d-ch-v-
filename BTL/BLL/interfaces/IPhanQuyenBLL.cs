using Model;

namespace BLL.interfaces
{
    public partial interface IPhanQuyenBLL
    {
        IReadOnlyList<ManHinhModel> GetDanhMuc();
        List<VaiTroModel> GetListVaiTro();
        List<QuyenModel> GetByVaiTro(int maVaiTro);
        void Update(CapNhatQuyenModel model, int maNVThucHien);
        List<QuyenModel> GetCuaNhanVien(int maNV);
        bool CoQuyen(int maNV, string manHinh, string hanhDong);
    }
}
