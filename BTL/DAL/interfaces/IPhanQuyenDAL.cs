using Model;

namespace DAL.interfaces
{
    public partial interface IPhanQuyenDAL
    {
        List<VaiTroModel> GetListVaiTro();
        List<QuyenModel> GetByVaiTro(int maVaiTro);
        void Update(int maVaiTro, string quyenJson, int maNVThucHien);
        KiemTraQuyenModel? KiemTra(int maNV, string manHinh, string hanhDong);
    }
}
