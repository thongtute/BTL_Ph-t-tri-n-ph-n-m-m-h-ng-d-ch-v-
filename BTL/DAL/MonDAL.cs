using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;
using System.Text.Json;

namespace DAL
{
    public class MonDAL : IMonDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public MonDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<MonModel> Search(TimKiemMonModel m, bool chiMonDangDung = false) => _dbHelper.Query<MonModel>("sp_mon_search",
            new { page_index = m.Page, page_size = m.PageSize, tukhoa = m.TuKhoa, manhom = m.MaNhom, kieugia = m.KieuGia, trangthai = m.TrangThai, dangdung = chiMonDangDung }, SP).ToList();

        public MonModel? GetById(int maMon) =>
            _dbHelper.QueryFirstOrDefault<MonModel>("sp_mon_get_by_id", new { mamon = maMon }, SP);

        public int Create(MonModel m) => _dbHelper.ExecuteScalar<int>("sp_mon_create", ThamSo(m), SP);

        public void Update(MonModel m)
        {
            var thamSo = new Dapper.DynamicParameters(ThamSo(m));
            thamSo.Add("mamon", m.MaMon);
            _dbHelper.Execute("sp_mon_update", thamSo, SP);
        }

        private static object ThamSo(MonModel m) => new
        {
            manhom = m.MaNhom, tenmon = m.TenMon, kieugia = m.KieuGia, size = m.Size, gia = m.Gia,
            mamathang = m.MaMatHang, khongquabep = m.KhongQuaBep, nguyenlieuphu = m.NguyenLieuPhu,
            songuoi = m.SoNguoi, hinhanh = m.HinhAnh, trangthai = m.TrangThai
        };

        public void UpdateTrangThai(int maMon, string trangThai) =>
            _dbHelper.Execute("sp_mon_update_trangthai", new { mamon = maMon, trangthai = trangThai }, SP);
    }

    public class TuyChonDAL : ITuyChonDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public TuyChonDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<NhomTuyChonModel> GetByMon(int maMon)
        {
            var nhom = _dbHelper.Query<NhomTuyChonModel>("sp_nhomtuychon_get_by_mon", new { mamon = maMon }, SP).ToList();
            var tuyChon = _dbHelper.Query<TuyChonModel>("sp_tuychon_get_by_mon", new { mamon = maMon }, SP).ToList();
            foreach (var n in nhom)
                n.TuyChon = tuyChon.Where(t => t.MaNhomTC == n.MaNhomTC).ToList();
            return nhom;
        }

        public NhomTuyChonModel? GetNhom(int maNhomTC) =>
            _dbHelper.QueryFirstOrDefault<NhomTuyChonModel>("sp_nhomtuychon_get_by_id", new { manhomtc = maNhomTC }, SP);

        public int SaveNhom(NhomTuyChonModel m) => _dbHelper.ExecuteScalar<int>("sp_nhomtuychon_save",
            new { manhomtc = m.MaNhomTC, mamon = m.MaMon, tennhom = m.TenNhom, loainhom = m.LoaiNhom, toithieu = m.SoChonToiThieu, toida = m.SoChonToiDa }, SP);

        public void SaveTuyChon(TuyChonModel m) => _dbHelper.Execute("sp_tuychon_save",
            new
            {
                matuychon = m.MaTuyChon, manhomtc = m.MaNhomTC, tentuychon = m.TenTuyChon, giacong = m.GiaCong,
                lamacdinh = m.LaMacDinh, mamathang = m.MaMatHang, soluongtru = m.SoLuongTru,
                mamonchon = m.MaMonChon, trangthai = m.TrangThai
            }, SP);

        public bool DeleteTuyChon(int maTuyChon) =>
            _dbHelper.ExecuteScalar<int>("sp_tuychon_delete", new { matuychon = maTuyChon }, SP) == 1;

        public bool DeleteNhom(int maNhomTC) =>
            _dbHelper.ExecuteScalar<int>("sp_nhomtuychon_delete", new { manhomtc = maNhomTC }, SP) == 1;
    }

    public class ComboDAL : IComboDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public ComboDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<ComboItemModel> GetByCombo(int maCombo) =>
            _dbHelper.Query<ComboItemModel>("sp_chitietcombo_get_by_combo", new { macombo = maCombo }, SP).ToList();

        public void Update(int maCombo, List<ComboItemModel> chiTiet) => _dbHelper.Execute("sp_chitietcombo_update",
            new { macombo = maCombo, chitiet = JsonSerializer.Serialize(chiTiet) }, SP);
    }

    public class CongThucDAL : ICongThucDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public CongThucDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<CongThucModel> GetByMon(int maMon) =>
            _dbHelper.Query<CongThucModel>("sp_congthucmon_get_by_mon", new { mamon = maMon }, SP).ToList();

        public void Update(int maMon, List<CongThucModel> chiTiet) => _dbHelper.Execute("sp_congthucmon_update",
            new { mamon = maMon, chitiet = JsonSerializer.Serialize(chiTiet) }, SP);
    }
}
