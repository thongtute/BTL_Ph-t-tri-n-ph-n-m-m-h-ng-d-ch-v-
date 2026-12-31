using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;
using System.Text.Json;

namespace DAL
{
    public class MatHangDAL : IMatHangDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public MatHangDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<MatHangModel> Search(TimKiemMatHangModel m) => _dbHelper.Query<MatHangModel>("sp_mathang_search",
            new { page_index = m.Page, page_size = m.PageSize, tukhoa = m.TuKhoa, loai = m.LoaiMatHang, duoitoithieu = m.DuoiTonToiThieu }, SP).ToList();

        public MatHangModel? GetById(int maMatHang) =>
            _dbHelper.QueryFirstOrDefault<MatHangModel>("sp_mathang_get_by_id", new { mamathang = maMatHang }, SP);

        public int Create(MatHangModel m) => _dbHelper.ExecuteScalar<int>("sp_mathang_create", ThamSo(m), SP);

        public void Update(MatHangModel m)
        {
            var thamSo = new Dapper.DynamicParameters(ThamSo(m));
            thamSo.Add("mamathang", m.MaMatHang);
            _dbHelper.Execute("sp_mathang_update", thamSo, SP);
        }

        private static object ThamSo(MatHangModel m) => new
        {
            tenmathang = m.TenMatHang, loaimathang = m.LoaiMatHang, donvikho = m.DonViKho, donvinhap = m.DonViNhap,
            hesoquydoi = m.HeSoQuyDoi, demtheocon = m.DemTheoCon, tontoithieu = m.TonToiThieu,
            nguonghut = m.NguongHut, cosoconmoikg = m.CoSoConMoiKg
        };

        public void Delete(int maMatHang) => _dbHelper.Execute("sp_mathang_delete", new { mamathang = maMatHang }, SP);

        public void CongTon(int maMatHang, decimal soLuong, int soCon, decimal? giaVon = null) =>
            _dbHelper.Execute("sp_mathang_cong_ton",
                new { mamathang = maMatHang, soluong = soLuong, socon = soCon, giavon = giaVon }, SP);

        public void GhiBienDong(int maMatHang, string loai, decimal soLuong, int? soCon, int? maCTDon, int? maPHH, int? maNV, string? ghiChu = null) =>
            _dbHelper.Execute("sp_biendongkho_create",
                new { mamathang = maMatHang, loai, soluong = soLuong, socon = soCon, mactdon = maCTDon, maphh = maPHH, manv = maNV, ghichu = ghiChu }, SP);
    }

    public class HaoHutDAL : IHaoHutDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public HaoHutDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<PhieuHaoHutModel> Search(TimKiemHaoHutModel m) => _dbHelper.Query<PhieuHaoHutModel>("sp_phieuhaohut_search",
            new { page_index = m.Page, page_size = m.PageSize, trangthai = m.TrangThai }, SP).ToList();

        public PhieuHaoHutModel? GetById(int maPHH) =>
            _dbHelper.QueryFirstOrDefault<PhieuHaoHutModel>("sp_phieuhaohut_get_by_id", new { maphh = maPHH }, SP);

        public int Create(int maMatHang, decimal soLuong, int? soCon, string lyDo, string cachXuLy, int maNVLap, int? maNVDuyet, string trangThai) =>
            _dbHelper.ExecuteScalar<int>("sp_phieuhaohut_create",
                new { mamathang = maMatHang, soluong = soLuong, socon = soCon, lydo = lyDo, cachxuly = cachXuLy, manvlap = maNVLap, manvduyet = maNVDuyet, trangthai = trangThai }, SP);

        public void UpdateTrangThai(int maPHH, string trangThai, int maNVDuyet) =>
            _dbHelper.Execute("sp_phieuhaohut_update_trangthai", new { maphh = maPHH, trangthai = trangThai, manvduyet = maNVDuyet }, SP);
    }
}
