using Model;

namespace BLL.interfaces
{
    public partial interface IDangNhapBLL
    {
        KetQuaDangNhapModel DangNhap(DangNhapModel model);
        KetQuaDangNhapModel DangNhapPin(DangNhapPinModel model);
        List<NhanVienPosModel> GetListPos();
        void QuenMatKhau(QuenMatKhauModel model);
        void CapLai(CapLaiModel model, int maNVThucHien);
    }
}
