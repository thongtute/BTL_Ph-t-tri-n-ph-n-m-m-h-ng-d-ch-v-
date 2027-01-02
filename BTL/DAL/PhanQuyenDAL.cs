using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;

namespace DAL
{
    public partial class PhanQuyenDAL : IPhanQuyenDAL
    {
        private readonly Idatahelper _dbHelper;
        public PhanQuyenDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<VaiTroModel> GetListVaiTro() =>
            _dbHelper.Query<VaiTroModel>("sp_vaitro_get_list",
                commandType: CommandType.StoredProcedure).ToList();

        public List<QuyenModel> GetByVaiTro(int maVaiTro) =>
            _dbHelper.Query<QuyenModel>("sp_vaitroquyen_get_by_vaitro",
                new { mavaitro = maVaiTro }, CommandType.StoredProcedure).ToList();

        public void Update(int maVaiTro, string quyenJson, int maNVThucHien) =>
            _dbHelper.Execute("sp_vaitroquyen_update",
                new { mavaitro = maVaiTro, quyen = quyenJson, manvthuchien = maNVThucHien },
                CommandType.StoredProcedure);

        public KiemTraQuyenModel? KiemTra(int maNV, string manHinh, string hanhDong) =>
            _dbHelper.QueryFirstOrDefault<KiemTraQuyenModel>("sp_nhanvien_kiem_tra_quyen",
                new { manv = maNV, manhinh = manHinh, hanhdong = hanhDong }, CommandType.StoredProcedure);
    }
}
