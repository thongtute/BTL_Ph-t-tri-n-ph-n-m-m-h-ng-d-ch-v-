using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;
using System.Text.Json;

namespace DAL
{
    public class DonDAL : IDonDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public DonDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public List<BanSoDoModel> GetSoDo(int? maKV) =>
            _dbHelper.Query<BanSoDoModel>("sp_ban_sodo", new { makv = maKV }, SP).ToList();

        public DonModel? GetById(int maDon) =>
            DayDu(_dbHelper.QueryFirstOrDefault<DonModel>("sp_don_get_by_id", new { madon = maDon }, SP));

        public DonModel? GetByBan(int maBan) =>
            DayDu(_dbHelper.QueryFirstOrDefault<DonModel>("sp_don_get_by_ban", new { maban = maBan }, SP));

        public List<DonModel> GetMangDi() =>
            _dbHelper.Query<DonModel>("sp_don_get_mang_di", commandType: SP).Select(d => DayDu(d)!).ToList();

        public List<DonModel> GetGop(int maDon) =>
            _dbHelper.Query<DonModel>("sp_don_get_gop", new { madon = maDon }, SP).ToList();

        private DonModel? DayDu(DonModel? don)
        {
            if (don == null) return null;
            don.BanGop = GetGop(don.MaDon).Select(d => d.TenBan!).ToList();
            don.ChiTiet = _dbHelper.Query<ChiTietDonModel>("sp_chitietdon_get_by_don", new { madon = don.MaDon }, SP).ToList();
            var tuyChon = _dbHelper.Query<ChiTietTuyChonModel>("sp_chitietdontuychon_get_by_don", new { madon = don.MaDon }, SP).ToList();
            foreach (var dong in don.ChiTiet)
                dong.TuyChon = tuyChon.Where(t => t.MaCTDon == dong.MaCTDon).ToList();
            don.TamTinh = don.ChiTiet.Where(c => c.TrangThai != "Đã hủy").Sum(c => c.ThanhTien);
            return don;
        }

        public int Create(DonModel m) => _dbHelper.ExecuteScalar<int>("sp_don_create",
            new
            {
                loaidon = m.LoaiDon, maban = m.MaBan, mapdb = m.MaPDB, madongop = m.MaDonGop, sokhach = m.SoKhach,
                manv = m.MaNVPhucVu, tiencoc = m.TienCoc, tenkhach = m.TenKhach, sdt = m.SDT, trangthai = m.TrangThai
            }, SP);

        public void Update(DonModel m) => _dbHelper.Execute("sp_don_update",
            new { madon = m.MaDon, maban = m.MaBan, madongop = m.MaDonGop, sokhach = m.SoKhach, tiencoc = m.TienCoc, lydohuy = m.LyDoHuy, trangthai = m.TrangThai }, SP);

        public ChiTietDonModel? GetDong(int maCTDon) =>
            _dbHelper.QueryFirstOrDefault<ChiTietDonModel>("sp_chitietdon_get_by_id", new { mactdon = maCTDon }, SP);

        public int CreateDong(ChiTietDonModel m) => _dbHelper.ExecuteScalar<int>("sp_chitietdon_create",
            new
            {
                madon = m.MaDon, mamon = m.MaMon, mactdoncha = m.MaCTDonCha, maphieubep = m.MaPhieuBep, soluong = m.SoLuong,
                sogram = m.SoGram, socon = m.SoCon, dongia = m.DonGia, thanhtien = m.ThanhTien, ghichu = m.GhiChu, trangthai = m.TrangThai
            }, SP);

        public void UpdateDong(ChiTietDonModel m) => _dbHelper.Execute("sp_chitietdon_update",
            new
            {
                mactdon = m.MaCTDon, madon = m.MaDon, maphieubep = m.MaPhieuBep, soluong = m.SoLuong, sogram = m.SoGram,
                socon = m.SoCon, dongia = m.DonGia, thanhtien = m.ThanhTien, ghichu = m.GhiChu, lydohuy = m.LyDoHuy,
                trangthai = m.TrangThai, bepdaxemhuy = m.BepDaXemHuy
            }, SP);

        public void DeleteDong(int maCTDon) => _dbHelper.Execute("sp_chitietdon_delete", new { mactdon = maCTDon }, SP);

        public void CreateTuyChon(int maCTDon, int maTuyChon, int soLuong, decimal giaTai) =>
            _dbHelper.Execute("sp_chitietdontuychon_create",
                new { mactdon = maCTDon, matuychon = maTuyChon, soluong = soLuong, giatai = giaTai }, SP);

        public int CreatePhieuBep(int maDon, int maNV) =>
            _dbHelper.ExecuteScalar<int>("sp_phieubep_create", new { madon = maDon, manv = maNV }, SP);

        public List<BienDongModel> GetBienDong(int maCTDon) =>
            _dbHelper.Query<BienDongModel>("sp_biendongkho_get_by_ctdon", new { mactdon = maCTDon }, SP).ToList();

        public List<DongBepModel> GetBep(bool lichSu) =>
            _dbHelper.Query<DongBepModel>("sp_bep_get_list", new { lichsu = lichSu }, SP).ToList();

        public List<DonModel> SearchGiaoHang(TimKiemGiaoHangModel m) => _dbHelper.Query<DonModel>("sp_don_search_giaohang",
            new { page_index = m.Page, page_size = m.PageSize, tukhoa = m.TuKhoa, trangthai = m.TrangThai }, SP).ToList();

        public void UpdateGiaoHang(int maDon, string diaChi, string? ghiChu) =>
            _dbHelper.Execute("sp_don_update_giaohang", new { madon = maDon, diachi = diaChi, ghichu = ghiChu }, SP);

        public void UpdateShipper(GiaoShipperModel m) => _dbHelper.Execute("sp_don_update_shipper",
            new { madon = m.MaDon, donvigiao = m.DonViGiao, tenshipper = m.TenShipper, sdtshipper = m.SDTShipper, phiship = m.PhiShip }, SP);
    }
}
