using BLL.Common;
using BLL.interfaces;
using DAL.interfaces;
using Model;
using DAL.Helper.interfaces;

namespace BLL
{
    public class KhoBLL : IKhoBLL
    {
        private readonly IMatHangDAL _matHang;
        private readonly ICongThucDAL _congThuc;
        private readonly IDonDAL _don;
        private readonly IThongBaoBLL _thongBao;
        public KhoBLL(IMatHangDAL matHang, ICongThucDAL congThuc, IDonDAL don, IThongBaoBLL thongBao)
        {
            _matHang = matHang;
            _congThuc = congThuc;
            _don = don;
            _thongBao = thongBao;
        }

        // Lượng nguyên liệu cần: công thức món + topping, theo số phần
        private Dictionary<int, decimal> NhuCau(int maMon, IEnumerable<ChiTietTuyChonModel> tuyChon, int soPhan)
        {
            var can = _congThuc.GetByMon(maMon).ToDictionary(c => c.MaMatHang, c => c.LuongDungMotPhan * soPhan);
            foreach (var t in tuyChon.Where(t => t.MaMatHang != null && t.SoLuongTru > 0))
                can[t.MaMatHang!.Value] = can.GetValueOrDefault(t.MaMatHang.Value) + t.SoLuongTru!.Value * t.SoLuong * soPhan;
            return can;
        }

        public void KiemTraDu(MonModel mon, IEnumerable<ChiTietTuyChonModel> tuyChon, int soPhan)
        {
            foreach (var (maMatHang, luong) in NhuCau(mon.MaMon, tuyChon, soPhan))
            {
                var matHang = _matHang.GetById(maMatHang)!;
                if (matHang.TonKhaDung < luong)
                    throw new BusinessException($"Không đủ nguyên liệu \"{matHang.TenMatHang}\" cho món {mon.TenMon}.");
            }
        }

        public void XuatNguyenLieu(ChiTietDonModel dong, int maNV)
        {
            // Món theo cân đã trừ hải sản và topping ngay khi xác nhận cân
            if (dong.KieuGia != KieuGia.CoDinh) return;
            foreach (var (maMatHang, luong) in NhuCau(dong.MaMon, dong.TuyChon, dong.SoLuong))
                Ghi(maMatHang, "SALE", -luong, 0, dong.MaCTDon, maNV);
        }

        public void XuatHaiSan(int maCTDon, int maMatHang, int soGram, int soCon, int maNV) =>
            Ghi(maMatHang, "SALE", -soGram / 1000m, -soCon, maCTDon, maNV);

        public void DieuChinhHaiSan(int maCTDon, int maMatHang, int gramThem, int conThem, int maNV)
        {
            if (gramThem != 0 || conThem != 0)
                Ghi(maMatHang, "ADJUST", -gramThem / 1000m, -conThem, maCTDon, maNV);
        }

        public void HoanKho(int maCTDon, bool daCheBien, int maNV)
        {
            foreach (var b in _don.GetBienDong(maCTDon).Where(b => b.SoLuong < 0))
            {
                Ghi(b.MaMatHang, "RETURN", -b.SoLuong, -b.SoCon, maCTDon, maNV);
                if (daCheBien)
                    Ghi(b.MaMatHang, "WASTE", b.SoLuong, b.SoCon, maCTDon, maNV);
            }
        }

        public void ChiaBienDong(int maCTDonCu, int maCTDonMoi, decimal tyLe, int maNV)
        {
            foreach (var b in _don.GetBienDong(maCTDonCu))
            {
                var phan = Math.Round(b.SoLuong * tyLe, 3);
                var con = (int)Math.Round(b.SoCon * tyLe);
                _matHang.GhiBienDong(b.MaMatHang, "ADJUST", -phan, -con, maCTDonCu, null, maNV);
                _matHang.GhiBienDong(b.MaMatHang, "ADJUST", phan, con, maCTDonMoi, null, maNV);
            }
        }

        public void CanhBaoTon(int maMatHang)
        {
            var m = _matHang.GetById(maMatHang)!;
            if (m.TonSo < 0)
                _thongBao.GuiVaiTro(VaiTroThongBao.QuanLy, "Tồn âm", $"{m.TenMatHang} đang tồn âm ({m.TonSo:0.###} {m.DonViKho}), cần bổ sung phiếu nhập.", maMatHang);
            else if (m.TonSo < m.TonToiThieu)
                _thongBao.GuiVaiTro(VaiTroThongBao.QuanLy, "Sắp hết", $"{m.TenMatHang} còn {m.TonSo:0.###} {m.DonViKho}, dưới mức tối thiểu.", maMatHang);
        }

        private void Ghi(int maMatHang, string loai, decimal soLuong, int soCon, int maCTDon, int maNV)
        {
            _matHang.CongTon(maMatHang, soLuong, soCon);
            _matHang.GhiBienDong(maMatHang, loai, soLuong, soCon, maCTDon, null, maNV);
        }
    }
}
