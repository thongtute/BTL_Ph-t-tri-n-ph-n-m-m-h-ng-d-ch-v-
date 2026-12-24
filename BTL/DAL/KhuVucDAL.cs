using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;

namespace DAL
{
    public class KhuVucDAL : IKhuVucDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public KhuVucDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<KhuVucModel> Search(TimKiemKhuVucModel m) => _dbHelper.Query<KhuVucModel>("sp_khuvuc_search",
            new { page_index = m.Page, page_size = m.PageSize, tukhoa = m.TuKhoa, trangthai = m.TrangThai }, SP).ToList();

        public KhuVucModel? GetById(int maKV) =>
            _dbHelper.QueryFirstOrDefault<KhuVucModel>("sp_khuvuc_get_by_id", new { makv = maKV }, SP);

        public int Create(KhuVucModel m) => _dbHelper.ExecuteScalar<int>("sp_khuvuc_create",
            new { tenkv = m.TenKV, mota = m.MoTa, thutu = m.ThuTu, trangthai = m.TrangThai }, SP);

        public void Update(KhuVucModel m) => _dbHelper.Execute("sp_khuvuc_update",
            new { makv = m.MaKV, tenkv = m.TenKV, mota = m.MoTa, thutu = m.ThuTu, trangthai = m.TrangThai }, SP);

        public int DemBanDangPhucVu(int maKV) =>
            _dbHelper.ExecuteScalar<int>("sp_khuvuc_dem_ban_dang_phuc_vu", new { makv = maKV }, SP);
    }
}
