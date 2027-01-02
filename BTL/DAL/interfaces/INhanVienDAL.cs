using Model;

namespace DAL.interfaces
{
    public partial interface INhanVienDAL
    {
        NhanVienModel? GetByTenDangNhap(string tenDangNhap);
        NhanVienModel? GetById(int maNV);
        List<NhanVienPosModel> GetListPos();
        // Trả về null nếu PIN đang bị khoá
        TrangThaiPinModel? GhiLanThuPin(int maNV, int soLanToiDa);
        void XoaDemSaiPin(int maNV);
        // Tham số null thì giữ nguyên; có ghi nhật ký
        void CapNhatBaoMat(int maNV, string? matKhauHash, string? maPinHash, int maNVThucHien, string hanhDong);
        void GhiNhatKy(int maNVThucHien, string hanhDong, int maNVBiTacDong);
    }
}
