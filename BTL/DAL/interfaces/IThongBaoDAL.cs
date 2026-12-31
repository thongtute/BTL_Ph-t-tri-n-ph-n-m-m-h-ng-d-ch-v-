using Model;

namespace DAL.interfaces
{
    public interface IThongBaoDAL
    {
        // Trả về mã những người nhận
        List<int> CreateTheoVaiTro(string[] vaiTro, string loai, string noiDung, int? maDoiTuong);
        void Create(int maNV, string loai, string noiDung, int? maDoiTuong);
        List<ThongBaoModel> GetList(int maNV, bool chuaDoc);
        void DaDoc(int maNV, int? maTB);
    }
}
