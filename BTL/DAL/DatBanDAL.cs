using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;
using System.Text.Json;

namespace DAL
{
    public class DatBanDAL : IDatBanDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public DatBanDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<PhieuDatBanModel> Search(TimKiemDatBanModel m) => _dbHelper.Query<PhieuDatBanModel>("sp_phieudatban_search",
            new { page_index = m.Page, page_size = m.PageSize, tukhoa = m.TuKhoa, trangthai = m.TrangThai, ngay = m.Ngay }, SP).ToList();

        public PhieuDatBanModel? GetById(int maPDB)
        {
            var phieu = _dbHelper.QueryFirstOrDefault<PhieuDatBanModel>("sp_phieudatban_get_by_id", new { mapdb = maPDB }, SP);
            if (phieu == null) return null;
            phieu.MaBan = _dbHelper.Query<int>("sp_phieudatban_ban_get", new { mapdb = maPDB }, SP).ToList();
            phieu.GiuHaiSan = _dbHelper.Query<GiuHaiSanModel>("sp_giuhaisan_get_by_pdb", new { mapdb = maPDB }, SP).ToList();
            return phieu;
        }

        public int Create(PhieuDatBanModel m, int maNV) => _dbHelper.ExecuteScalar<int>("sp_phieudatban_create",
            new
            {
                tenkhach = m.TenKhach, sdt = m.SDT, sokhach = m.SoKhach, thoigianden = m.ThoiGianDen, khuvuc = m.KhuVucMongMuon,
                ghichu = m.GhiChu, tiencoc = m.TienCoc, hinhthuccoc = m.HinhThucCoc, maca = m.MaCa, manv = maNV
            }, SP);

        public void Update(PhieuDatBanModel m) => _dbHelper.Execute("sp_phieudatban_update",
            new
            {
                mapdb = m.MaPDB, tenkhach = m.TenKhach, sdt = m.SDT, sokhach = m.SoKhach, thoigianden = m.ThoiGianDen,
                khuvuc = m.KhuVucMongMuon, ghichu = m.GhiChu, tiencoc = m.TienCoc, hinhthuccoc = m.HinhThucCoc, maca = m.MaCa
            }, SP);

        public void UpdateTrangThai(int maPDB, string trangThai, string? lyDo = null) =>
            _dbHelper.Execute("sp_phieudatban_update_trangthai", new { mapdb = maPDB, trangthai = trangThai, lydo = lyDo }, SP);

        public void SaveBan(int maPDB, List<int> maBan) =>
            _dbHelper.Execute("sp_phieudatban_ban_save", new { mapdb = maPDB, ban = JsonSerializer.Serialize(maBan) }, SP);

        public List<BanDuocDatModel> GetTrongKhoang(DateTime tu, DateTime den, int boQua = 0) =>
            _dbHelper.Query<BanDuocDatModel>("sp_phieudatban_get_trong_khoang", new { tu, den, boqua = boQua }, SP).ToList();

        public List<PhieuDatBanModel> GetQuaGio(DateTime moc) =>
            _dbHelper.Query<PhieuDatBanModel>("sp_phieudatban_get_qua_gio", new { moc }, SP).ToList();

        public void CreateGiu(int maPDB, GiuHaiSanModel g) => _dbHelper.Execute("sp_giuhaisan_create",
            new { mapdb = maPDB, mamathang = g.MaMatHang, socon = g.SoCon, sogram = g.SoGram }, SP);

        public void DeleteGiu(int maPDB) => _dbHelper.Execute("sp_giuhaisan_delete_by_pdb", new { mapdb = maPDB }, SP);

        public void NhaGiu(int maPDB) => _dbHelper.Execute("sp_giuhaisan_nha_by_pdb", new { mapdb = maPDB }, SP);

        public void TruGiu(int maPDB, int maMatHang, int soGram, int soCon) => _dbHelper.Execute("sp_giuhaisan_tru",
            new { mapdb = maPDB, mamathang = maMatHang, sogram = soGram, socon = soCon }, SP);

        public int? GetCaDangMo() => _dbHelper.QueryFirstOrDefault<int?>("sp_cathungan_get_dang_mo", commandType: SP);
    }
}
