using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;
using System.Text.Json;

namespace DAL
{
    public class ThongBaoDAL : IThongBaoDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public ThongBaoDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<int> CreateTheoVaiTro(string[] vaiTro, string loai, string noiDung, int? maDoiTuong) =>
            _dbHelper.Query<int>("sp_thongbao_create_by_vaitro",
                new { vaitro = JsonSerializer.Serialize(vaiTro), loai, noidung = noiDung, madoituong = maDoiTuong }, SP).ToList();

        public void Create(int maNV, string loai, string noiDung, int? maDoiTuong) =>
            _dbHelper.Execute("sp_thongbao_create", new { manv = maNV, loai, noidung = noiDung, madoituong = maDoiTuong }, SP);

        public List<ThongBaoModel> GetList(int maNV, bool chuaDoc) =>
            _dbHelper.Query<ThongBaoModel>("sp_thongbao_get_list", new { manv = maNV, chuadoc = chuaDoc }, SP).ToList();

        public void DaDoc(int maNV, int? maTB) => _dbHelper.Execute("sp_thongbao_dadoc", new { manv = maNV, matb = maTB }, SP);
    }
}
