using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;

namespace DAL
{
    public class BanDAL : IBanDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public BanDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<BanModel> Search(TimKiemBanModel m) => _dbHelper.Query<BanModel>("sp_ban_search",
            new { page_index = m.Page, page_size = m.PageSize, tukhoa = m.TuKhoa, makv = m.MaKV, trangthai = m.TrangThai, socho = m.SoCho }, SP).ToList();

        public BanModel? GetById(int maBan) =>
            _dbHelper.QueryFirstOrDefault<BanModel>("sp_ban_get_by_id", new { maban = maBan }, SP);

        public int Create(BanModel m) => _dbHelper.ExecuteScalar<int>("sp_ban_create",
            new { makv = m.MaKV, tenban = m.TenBan, socho = m.SoCho, trangthai = m.TrangThai }, SP);

        public void Update(BanModel m) => _dbHelper.Execute("sp_ban_update",
            new { maban = m.MaBan, makv = m.MaKV, tenban = m.TenBan, socho = m.SoCho, trangthai = m.TrangThai }, SP);

        public void UpdateTrangThai(int maBan, string trangThai) =>
            _dbHelper.Execute("sp_ban_update_trangthai", new { maban = maBan, trangthai = trangThai }, SP);
    }
}
