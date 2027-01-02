using BLL.Common;
using BLL.interfaces;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    public class DatBanBLL : IDatBanBLL
    {
        private readonly IDatBanDAL _res;
        private readonly IDonDAL _don;
        private readonly IBanDAL _ban;
        private readonly IMatHangDAL _matHang;
        private readonly ICauHinhDAL _cauHinh;
        private readonly INhatKyDAL _nhatKy;
        private readonly IThongBaoBLL _thongBao;
        private readonly IRealtime _realtime;
        private readonly IGiaoDich _giaoDich;

        public DatBanBLL(IDatBanDAL res, IDonDAL don, IBanDAL ban, IMatHangDAL matHang, ICauHinhDAL cauHinh,
            INhatKyDAL nhatKy, IThongBaoBLL thongBao, IRealtime realtime, IGiaoDich giaoDich)
        {
            _res = res;
            _don = don;
            _ban = ban;
            _matHang = matHang;
            _cauHinh = cauHinh;
            _nhatKy = nhatKy;
            _thongBao = thongBao;
            _realtime = realtime;
            _giaoDich = giaoDich;
        }

        public ResponseModel Search(TimKiemDatBanModel model)
        {
            PhanTrang.ChuanHoa(model);
            return PhanTrang.KetQua(_res.Search(model), model);
        }

        public PhieuDatBanModel GetById(int maPDB) =>
            _res.GetById(maPDB) ?? throw new BusinessException("Không tìm thấy phiếu đặt bàn.", 404);

        // Bàn chưa bị đặt trong khung giờ, ưu tiên bàn vừa số khách
        public List<BanModel> GoiYBan(DateTime thoiGianDen, int soKhach)
        {
            var daDat = BanDaDat(thoiGianDen, 0).Select(p => p.MaBan).ToHashSet();
            var ban = _ban.Search(new TimKiemBanModel { Page = 1, PageSize = 10000 })
                .Where(b => b.TrangThai != TrangThaiBan.NgungDung && !daDat.Contains(b.MaBan));
            return ban.OrderBy(b => b.SoCho < soKhach).ThenBy(b => Math.Abs(b.SoCho - soKhach)).ThenBy(b => b.TenBan).ToList();
        }

        // Trùng khung giờ: cùng bàn, giờ đến cách nhau ít hơn thời lượng dùng bữa
        private List<BanDuocDatModel> BanDaDat(DateTime thoiGianDen, int boQua)
        {
            // Thiếu tham số thì giờ đến là năm 1, cộng trừ phút sẽ tràn
            if (thoiGianDen.Year is < 2000 or > 9000)
                throw new BusinessException("Vui lòng chọn giờ đến hợp lệ.");
            var phut = _cauHinh.Get().ThoiLuongDungBua;
            return _res.GetTrongKhoang(thoiGianDen.AddMinutes(-phut), thoiGianDen.AddMinutes(phut), boQua);
        }

        public PhieuDatBanModel Create(PhieuDatBanModel model, int maNV)
        {
            int maPDB;
            using (var giaoDich = _giaoDich.BatDau())
            {
                model.MaPDB = 0;
                KiemTra(model);
                KiemTraCoc(model, null);
                maPDB = _res.Create(model, maNV);
                LuuBanVaHangGiu(maPDB, model);
                giaoDich.Complete();
            }
            XuLyTuDong();
            return GetById(maPDB);
        }

        public PhieuDatBanModel Update(PhieuDatBanModel model)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var cu = LayDangCho(model.MaPDB);
                KiemTra(model);
                KiemTraCoc(model, cu);
                _res.DeleteGiu(model.MaPDB);
                _res.Update(model);
                LuuBanVaHangGiu(model.MaPDB, model);
                giaoDich.Complete();
            }
            XuLyTuDong();
            return GetById(model.MaPDB);
        }

        public void Huy(HuyDatBanModel model, int maNV)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var phieu = LayDangCho(model.MaPDB);
                _res.UpdateTrangThai(model.MaPDB, "Đã hủy", model.LyDo);
                _res.NhaGiu(model.MaPDB);
                _nhatKy.Ghi(maNV, "Hủy đặt bàn", "PhieuDatBan", model.MaPDB, sau: new { model.LyDo });
                _thongBao.GuiVaiTro(VaiTroThongBao.ThuNganQuanLy, "Hủy đặt bàn",
                    $"{phieu.TenKhach} ({phieu.SDT}) hủy bàn lúc {phieu.ThoiGianDen:HH:mm dd/MM}." +
                    (phieu.TienCoc > 0 ? $" Cần xử lý tiền cọc {phieu.TienCoc:0} đ." : ""), model.MaPDB);
                giaoDich.Complete();
            }
            XuLyTuDong();
        }

        public DonModel CheckIn(CheckInModel model, int maNV)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var phieu = LayDangCho(model.MaPDB);
                var maBan = (model.MaBan.Count > 0 ? model.MaBan : phieu.MaBan).Distinct().ToList();
                if (maBan.Count == 0)
                    throw new BusinessException("Phiếu chưa gán bàn, hãy chọn bàn.");
                foreach (var ma in maBan)
                {
                    var ban = _ban.GetById(ma) ?? throw new BusinessException("Không tìm thấy bàn.", 404);
                    if (ban.TrangThai is not (TrangThaiBan.Trong or TrangThaiBan.DaDat) || _don.GetByBan(ma) != null)
                        throw new BusinessException($"Bàn {ban.TenBan} đang có khách, hãy chọn bàn khác.");
                }

                maDon = _don.Create(new DonModel
                {
                    LoaiDon = LoaiDon.TaiQuan, MaBan = maBan[0], MaPDB = phieu.MaPDB, SoKhach = model.SoKhach,
                    MaNVPhucVu = maNV, TienCoc = phieu.TienCoc, TenKhach = phieu.TenKhach, SDT = phieu.SDT,
                    TrangThai = TrangThaiDon.DangAn
                });
                // Nhiều bàn thì gộp sẵn vào đơn của bàn đầu tiên
                foreach (var ma in maBan.Skip(1))
                    _don.Create(new DonModel
                    {
                        LoaiDon = LoaiDon.TaiQuan, MaBan = ma, MaPDB = phieu.MaPDB, MaDonGop = maDon,
                        MaNVPhucVu = maNV, TrangThai = TrangThaiDon.DaGop
                    });
                foreach (var ma in maBan)
                    _ban.UpdateTrangThai(ma, TrangThaiBan.DangPhucVu);

                _res.SaveBan(phieu.MaPDB, maBan);
                _res.UpdateTrangThai(phieu.MaPDB, "Đã đến");
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            XuLyTuDong();
            return _don.GetById(maDon)!;
        }

        public void XuLyTuDong()
        {
            using var giaoDich = _giaoDich.BatDau();
            var cauHinh = _cauHinh.Get();
            var bayGio = DateTime.Now;
            var thayDoi = false;

            foreach (var phieu in _res.GetQuaGio(bayGio.AddMinutes(-cauHinh.NguongNoShow)))
            {
                _res.UpdateTrangThai(phieu.MaPDB, "No-show");
                _res.NhaGiu(phieu.MaPDB);
                _thongBao.GuiVaiTro(VaiTroThongBao.ThuNganQuanLy, "No-show",
                    $"{phieu.TenKhach} ({phieu.SDT}) không đến lúc {phieu.ThoiGianDen:HH:mm dd/MM}.", phieu.MaPDB);
                thayDoi = true;
            }

            // Bàn chuyển Đã đặt trước giờ đến một khoảng cấu hình được
            var canGiu = _res.GetTrongKhoang(bayGio.AddMinutes(-cauHinh.NguongNoShow - 1), bayGio.AddMinutes(cauHinh.ThoiGianGiuBan))
                .Select(p => p.MaBan).ToHashSet();
            foreach (var ban in _don.GetSoDo(null))
            {
                var moi = ban.TrangThai == TrangThaiBan.Trong && canGiu.Contains(ban.MaBan) ? TrangThaiBan.DaDat
                    : ban.TrangThai == TrangThaiBan.DaDat && !canGiu.Contains(ban.MaBan) ? TrangThaiBan.Trong
                    : null;
                if (moi == null) continue;
                _ban.UpdateTrangThai(ban.MaBan, moi);
                thayDoi = true;
            }
            if (thayDoi) _realtime.GuiTatCa(SuKien.BanThayDoi);
            giaoDich.Complete();
        }

        private PhieuDatBanModel LayDangCho(int maPDB)
        {
            var phieu = GetById(maPDB);
            if (phieu.TrangThai != "Đã đặt")
                throw new BusinessException($"Phiếu đang ở trạng thái {phieu.TrangThai}.");
            return phieu;
        }

        private void KiemTra(PhieuDatBanModel model)
        {
            model.TenKhach = model.TenKhach.Trim();
            if (model.ThoiGianDen < DateTime.Now.AddMinutes(-5))
                throw new BusinessException("Giờ đến phải từ hiện tại trở đi.");

            model.MaBan = model.MaBan.Distinct().ToList();
            var daDat = BanDaDat(model.ThoiGianDen, model.MaPDB);
            foreach (var ma in model.MaBan)
            {
                var ban = _ban.GetById(ma) ?? throw new BusinessException("Không tìm thấy bàn.", 404);
                if (ban.TrangThai == TrangThaiBan.NgungDung)
                    throw new BusinessException($"Bàn {ban.TenBan} đã ngưng dùng.");
                var trung = daDat.FirstOrDefault(p => p.MaBan == ma);
                if (trung != null)
                    throw new BusinessException($"Bàn {ban.TenBan} đã được {trung.TenKhach} đặt lúc {trung.ThoiGianDen:HH:mm}. Hãy chọn bàn khác.", 409);
            }
        }

        // Tiền cọc thuộc ca thu ngân đang mở lúc nhận
        private void KiemTraCoc(PhieuDatBanModel model, PhieuDatBanModel? cu)
        {
            if (model.TienCoc == 0)
            {
                if (cu is { TienCoc: > 0 })
                    throw new BusinessException("Phiếu đã nhận cọc, không xoá tiền cọc được.");
                model.HinhThucCoc = null;
                model.MaCa = null;
                return;
            }
            if (cu is { TienCoc: > 0 })
            {
                if (cu.TienCoc != model.TienCoc)
                    throw new BusinessException("Tiền cọc đã ghi vào ca, không sửa được.");
                model.HinhThucCoc = cu.HinhThucCoc;
                model.MaCa = cu.MaCa;
                return;
            }
            if (model.HinhThucCoc is not ("Tiền mặt" or "Chuyển khoản"))
                throw new BusinessException("Hình thức cọc phải là Tiền mặt hoặc Chuyển khoản.");
            model.MaCa = _res.GetCaDangMo()
                ?? throw new BusinessException("Chưa có ca thu ngân đang mở nên chưa nhận cọc được.");
        }

        private void LuuBanVaHangGiu(int maPDB, PhieuDatBanModel model)
        {
            _res.SaveBan(maPDB, model.MaBan);
            foreach (var g in model.GiuHaiSan)
            {
                var matHang = _matHang.GetById(g.MaMatHang);
                if (matHang?.LoaiMatHang != LoaiMatHang.HaiSan)
                    throw new BusinessException("Chỉ giữ được mặt hàng hải sản sống.");
                g.SoCon = g.SoCon > 0 ? g.SoCon : null;
                g.SoGram = g.SoGram > 0 ? g.SoGram : null;
                if (g.SoCon == null && g.SoGram == null)
                    throw new BusinessException("Hàng giữ phải có số con hoặc số gram.");
                // Đọc lại sau mỗi dòng nên đã tính cả phần giữ của các dòng trước
                if ((g.SoGram ?? 0) / 1000m > matHang.TonKhaDung || (g.SoCon ?? 0) > (matHang.DemTheoCon ? matHang.TonSoCon - matHang.SoConDangGiu : int.MaxValue))
                    throw new BusinessException($"Không đủ {matHang.TenMatHang} để giữ (còn {matHang.TonKhaDung:0.###} kg).");
                _res.CreateGiu(maPDB, g);
            }
        }
    }
}
