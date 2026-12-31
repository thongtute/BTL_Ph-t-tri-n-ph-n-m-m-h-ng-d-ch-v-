using BLL.Common;
using BLL.interfaces;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    public class BepBLL : IBepBLL
    {
        private readonly IDonDAL _res;
        private readonly IMonDAL _mon;
        private readonly ICauHinhDAL _cauHinh;
        private readonly IThongBaoBLL _thongBao;
        private readonly IRealtime _realtime;
        private readonly IGiaoDich _giaoDich;

        public BepBLL(IDonDAL res, IMonDAL mon, ICauHinhDAL cauHinh, IThongBaoBLL thongBao, IRealtime realtime, IGiaoDich giaoDich)
        {
            _res = res;
            _mon = mon;
            _cauHinh = cauHinh;
            _thongBao = thongBao;
            _realtime = realtime;
            _giaoDich = giaoDich;
        }

        public List<PhieuBepModel> GetList(bool lichSu)
        {
            var nguong = _cauHinh.Get().NguongMonChoLau;
            var dong = _res.GetBep(lichSu);
            foreach (var d in dong)
                d.QuaLau = d.TrangThai is TrangThaiDong.Cho or TrangThaiDong.DangLam && d.SoPhutCho >= nguong;
            // Sau khi tách bàn, một phiếu có thể có món ở hai bàn
            return dong.GroupBy(d => new { d.MaPhieuBep, d.MaDon }).Select(g =>
            {
                var d = g.First();
                return new PhieuBepModel
                {
                    MaPhieuBep = d.MaPhieuBep, SoPhieu = d.SoPhieu, ThoiGianGui = d.ThoiGianGui, MaDon = d.MaDon,
                    LoaiDon = d.LoaiDon, TenBan = d.TenBan, Mon = g.ToList()
                };
            }).ToList();
        }

        public void DoiTrangThai(TrangThaiMonModel model)
        {
            using var giaoDich = _giaoDich.BatDau();
            var (don, dong) = QuyTacDon.LayDongBep(_res, model.MaCTDon);
            if (dong.MaPhieuBep == null)
                throw new BusinessException("Món chưa được gửi bếp.");

            // Chờ → Đang làm → Xong; Xong → Đang làm là hoàn tác khi chưa ra món
            var hopLe = (dong.TrangThai, model.TrangThai) is
                (TrangThaiDong.Cho, TrangThaiDong.DangLam) or
                (TrangThaiDong.DangLam, TrangThaiDong.Xong) or
                (TrangThaiDong.Xong, TrangThaiDong.DangLam);
            if (!hopLe)
                throw new BusinessException($"Không chuyển được từ {dong.TrangThai} sang {model.TrangThai}.");

            dong.TrangThai = model.TrangThai;
            _res.UpdateDong(dong);
            QuyTacDon.CapNhatCombo(_res, don.MaDon);
            // Đơn giao hàng: mọi món bếp xong thì chờ shipper, hoàn tác thì quay lại đang làm
            if (don.LoaiDon == LoaiDon.GiaoHang)
            {
                var conLam = _res.GetById(don.MaDon)!.ChiTiet
                    .Any(c => c.MaPhieuBep != null && c.TrangThai is TrangThaiDong.Cho or TrangThaiDong.DangLam);
                don.TrangThai = conLam ? TrangThaiDon.DangLam : TrangThaiDon.ChoShipper;
                _res.Update(don);
            }
            if (model.TrangThai == TrangThaiDong.Xong)
                _thongBao.GuiNhanVien(don.MaNVPhucVu, "Món xong", $"{dong.TenMon} ({don.TenBan ?? don.LoaiDon}) đã xong.", dong.MaCTDon);
            _realtime.GuiTatCa(SuKien.BepThayDoi);
            _realtime.GuiTatCa(SuKien.BanThayDoi);
            giaoDich.Complete();
        }

        public void DaXemHuy(int maCTDon)
        {
            using var giaoDich = _giaoDich.BatDau();
            var dong = _res.GetDong(maCTDon) ?? throw new BusinessException("Không tìm thấy món.", 404);
            if (dong.TrangThai != TrangThaiDong.DaHuy)
                throw new BusinessException("Món này không bị hủy.");
            dong.BepDaXemHuy = true;
            _res.UpdateDong(dong);
            _realtime.GuiTatCa(SuKien.BepThayDoi);
            giaoDich.Complete();
        }

        public void BaoHet(BaoHetModel model)
        {
            using var giaoDich = _giaoDich.BatDau();
            var mon = _mon.GetById(model.MaMon) ?? throw new BusinessException("Không tìm thấy món.", 404);
            var tu = model.Het ? TrangThaiMon.DangBan : TrangThaiMon.Het;
            var sang = model.Het ? TrangThaiMon.Het : TrangThaiMon.DangBan;
            if (mon.TrangThai != tu)
                throw new BusinessException($"Món đang ở trạng thái {mon.TrangThai}.");

            _mon.UpdateTrangThai(mon.MaMon, sang);
            var ten = mon.Size == null ? mon.TenMon : $"{mon.TenMon} ({mon.Size})";
            _thongBao.GuiVaiTro(VaiTroThongBao.PhucVuThuNgan, model.Het ? "Hết món" : "Còn món",
                model.Het ? $"{ten} đã hết." : $"{ten} đã có lại.", mon.MaMon);
            _realtime.GuiTatCa(SuKien.MonThayDoi, new { mon.MaMon, TrangThai = sang });
            giaoDich.Complete();
        }
    }
}
