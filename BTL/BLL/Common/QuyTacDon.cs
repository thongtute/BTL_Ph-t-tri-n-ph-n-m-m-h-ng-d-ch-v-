using DAL.interfaces;
using Model;

namespace BLL.Common
{
    public static class QuyTacDon
    {
        // Còn sửa được món. Đơn giao hàng chỉ sửa được khi chưa gửi bếp
        public static bool DangMo(string trangThai) =>
            trangThai is TrangThaiDon.DangAn or TrangThaiDon.ChoThanhToan or TrangThaiDon.MoiNhan;

        // Bếp vẫn làm món của đơn đã trả tiền (mang đi) và đơn giao hàng đang làm
        public static (DonModel Don, ChiTietDonModel Dong) LayDongBep(IDonDAL don, int maCTDon)
        {
            var maDon = don.GetDong(maCTDon)?.MaDon ?? throw new BusinessException("Không tìm thấy món trong đơn.", 404);
            var d = don.GetById(maDon)!;
            if (!DangMo(d.TrangThai) && d.TrangThai is not (TrangThaiDon.DaChot or TrangThaiDon.DangLam or TrangThaiDon.ChoShipper))
                throw new BusinessException($"Đơn đang ở trạng thái {d.TrangThai}, không thao tác được.");
            return (d, d.ChiTiet.First(c => c.MaCTDon == maCTDon));
        }

        public static DonModel LayDangMo(IDonDAL don, int maDon)
        {
            var d = don.GetById(maDon) ?? throw new BusinessException("Không tìm thấy đơn.", 404);
            if (!DangMo(d.TrangThai))
                throw new BusinessException($"Đơn đang ở trạng thái {d.TrangThai}, không thao tác được.");
            return d;
        }

        // Tìm đơn đang mở chứa một dòng món
        public static (DonModel Don, ChiTietDonModel Dong) LayDong(IDonDAL don, int maCTDon)
        {
            var maDon = don.GetDong(maCTDon)?.MaDon ?? throw new BusinessException("Không tìm thấy món trong đơn.", 404);
            var d = LayDangMo(don, maDon);
            return (d, d.ChiTiet.First(c => c.MaCTDon == maCTDon));
        }

        // Gọi thêm sau khi in tạm tính thì đơn và bàn quay lại đang phục vụ
        public static void GoiThem(IDonDAL don, IBanDAL ban, DonModel d)
        {
            if (d.TrangThai != TrangThaiDon.ChoThanhToan) return;
            d.TrangThai = TrangThaiDon.DangAn;
            don.Update(d);
            if (d.MaBan != null) ban.UpdateTrangThai(d.MaBan.Value, TrangThaiBan.DangPhucVu);
        }

        public static decimal LamTron(decimal so) => Math.Round(so, 0, MidpointRounding.AwayFromZero);

        // Phí phục vụ, VAT và tổng trước khi trừ cọc. Phí phục vụ chỉ tính cho đơn tại quán
        public static (decimal PhiPhucVu, decimal VAT, decimal Tong) TinhPhi(decimal tamTinh, decimal giam, string loaiDon, CauHinhModel cauHinh)
        {
            var sauGiam = tamTinh - giam;
            var phi = loaiDon == LoaiDon.TaiQuan ? LamTron(sauGiam * cauHinh.PhanTramPhiPhucVu / 100) : 0;
            var vat = LamTron((sauGiam + phi) * cauHinh.PhanTramVAT / 100);
            var tong = sauGiam + phi + vat;
            if (cauHinh.LamTronTien)
                tong = Math.Round(tong / 1000, 0, MidpointRounding.AwayFromZero) * 1000;
            return (phi, vat, tong);
        }

        // Trạng thái dòng combo = món con chậm nhất chưa hủy
        public static void CapNhatCombo(IDonDAL don, int maDon)
        {
            var d = don.GetById(maDon)!;
            foreach (var cha in d.ChiTiet.Where(c => c.KieuGia == KieuGia.Combo && c.TrangThai != TrangThaiDong.DaHuy))
            {
                var con = d.ChiTiet.Where(c => c.MaCTDonCha == cha.MaCTDon && c.TrangThai != TrangThaiDong.DaHuy).ToList();
                if (con.Count == 0) continue;
                var trangThai = con.OrderBy(c => TrangThaiDong.Bac(c.TrangThai)).First().TrangThai;
                if (trangThai == cha.TrangThai) continue;
                cha.TrangThai = trangThai;
                don.UpdateDong(cha);
            }
        }
    }
}
