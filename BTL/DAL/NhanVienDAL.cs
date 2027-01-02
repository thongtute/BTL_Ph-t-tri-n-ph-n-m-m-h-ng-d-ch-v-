using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;

namespace DAL
{
    public partial class NhanVienDAL : INhanVienDAL
    {
        private readonly Idatahelper _dbHelper;
        public NhanVienDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public NhanVienModel? GetByTenDangNhap(string tenDangNhap) =>
            _dbHelper.QueryFirstOrDefault<NhanVienModel>("sp_nhanvien_get_by_tendangnhap",
                new { tendangnhap = tenDangNhap }, CommandType.StoredProcedure);

        public NhanVienModel? GetById(int maNV) =>
            _dbHelper.QueryFirstOrDefault<NhanVienModel>("sp_nhanvien_get_by_id",
                new { manv = maNV }, CommandType.StoredProcedure);

        public List<NhanVienPosModel> GetListPos() =>
            _dbHelper.Query<NhanVienPosModel>("sp_nhanvien_get_list_pos",
                commandType: CommandType.StoredProcedure).ToList();

        public TrangThaiPinModel? GhiLanThuPin(int maNV, int soLanToiDa) =>
            _dbHelper.QueryFirstOrDefault<TrangThaiPinModel>("sp_nhanvien_ghi_lan_thu_pin",
                new { manv = maNV, solantoida = soLanToiDa }, CommandType.StoredProcedure);

        public void XoaDemSaiPin(int maNV) =>
            _dbHelper.Execute("sp_nhanvien_xoa_dem_sai_pin",
                new { manv = maNV }, CommandType.StoredProcedure);

        public void CapNhatBaoMat(int maNV, string? matKhauHash, string? maPinHash, int maNVThucHien, string hanhDong) =>
            _dbHelper.Execute("sp_nhanvien_cap_nhat_bao_mat",
                new { manv = maNV, matkhau = matKhauHash, mapin = maPinHash, manvthuchien = maNVThucHien, hanhdong = hanhDong },
                CommandType.StoredProcedure);

        public void GhiNhatKy(int maNVThucHien, string hanhDong, int maNVBiTacDong) =>
            _dbHelper.Execute("sp_nhatky_create",
                new { manv = maNVThucHien, hanhdong = hanhDong, doituong = "NhanVien", madoituong = maNVBiTacDong },
                CommandType.StoredProcedure);
    }
}
