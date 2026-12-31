using BLL.Common;
using BLL.interfaces;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    public class DonBLL : IDonBLL
    {
        private readonly IDonDAL _res;
        private readonly IBanDAL _ban;
        private readonly IDatBanDAL _datBan;
        private readonly ICauHinhDAL _cauHinh;
        private readonly INhatKyDAL _nhatKy;
        private readonly IKhoBLL _kho;
        private readonly IRealtime _realtime;
        private readonly IGiaoDich _giaoDich;

        public DonBLL(IDonDAL res, IBanDAL ban, IDatBanDAL datBan, ICauHinhDAL cauHinh, INhatKyDAL nhatKy,
            IKhoBLL kho, IRealtime realtime, IGiaoDich giaoDich)
        {
            _res = res;
            _ban = ban;
            _datBan = datBan;
            _cauHinh = cauHinh;
            _nhatKy = nhatKy;
            _kho = kho;
            _realtime = realtime;
            _giaoDich = giaoDich;
        }

        public List<BanSoDoModel> GetSoDo(int? maKV) => _res.GetSoDo(maKV);

        public DonModel GetById(int maDon) =>
            _res.GetById(maDon) ?? throw new BusinessException("Không tìm thấy đơn.", 404);

        public DonModel GetByBan(int maBan) =>
            _res.GetByBan(maBan) ?? throw new BusinessException("Bàn này không có đơn đang phục vụ.", 404);

        public List<DonModel> GetMangDi() => _res.GetMangDi();

        public DonModel MoBan(MoBanModel model, int maNV)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var ban = LayBan(model.MaBan);
                if (ban.TrangThai is not (TrangThaiBan.Trong or TrangThaiBan.DaDat) || _res.GetByBan(ban.MaBan) != null)
                    throw new BusinessException($"Bàn {ban.TenBan} đang ở trạng thái {ban.TrangThai}, không mở được.");

                var cauHinh = _cauHinh.Get();
                var bayGio = DateTime.Now;
                var phieu = _datBan.GetTrongKhoang(bayGio.AddMinutes(-cauHinh.NguongNoShow), bayGio.AddMinutes(cauHinh.ThoiLuongDungBua))
                    .Where(p => p.MaBan == ban.MaBan).OrderBy(p => p.ThoiGianDen).FirstOrDefault();
                if (phieu != null && !model.XacNhan)
                    throw new BusinessException($"Bàn có khách đặt lúc {phieu.ThoiGianDen:HH:mm} ({phieu.TenKhach}). Gửi lại với xacNhan = true nếu vẫn muốn mở.", 409);

                maDon = _res.Create(new DonModel
                {
                    LoaiDon = LoaiDon.TaiQuan, MaBan = ban.MaBan, SoKhach = model.SoKhach,
                    MaNVPhucVu = maNV, TrangThai = TrangThaiDon.DangAn
                });
                _ban.UpdateTrangThai(ban.MaBan, TrangThaiBan.DangPhucVu);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            return GetById(maDon);
        }

        public DonModel TaoMangDi(MangDiModel model, int maNV)
        {
            var maDon = _res.Create(new DonModel
            {
                LoaiDon = LoaiDon.MangDi, MaNVPhucVu = maNV, TrangThai = TrangThaiDon.DangAn,
                TenKhach = PhanTrang.RongThanhNull(model.TenKhach), SDT = PhanTrang.RongThanhNull(model.SDT)
            });
            return GetById(maDon);
        }

        public void DaDon(int maBan)
        {
            using var giaoDich = _giaoDich.BatDau();
            var ban = LayBan(maBan);
            if (ban.TrangThai != TrangThaiBan.CanDon)
                throw new BusinessException("Bàn không ở trạng thái Cần dọn.");
            _ban.UpdateTrangThai(maBan, TrangThaiBan.Trong);
            _realtime.GuiTatCa(SuKien.BanThayDoi);
            giaoDich.Complete();
        }

        // In tạm tính: đơn chuyển Chờ thanh toán. Voucher và thanh toán thuộc giai đoạn thu ngân.
        public TamTinhModel TamTinh(int maDon)
        {
            using var giaoDich = _giaoDich.BatDau();
            var don = QuyTacDon.LayDangMo(_res, maDon);
            if (don.LoaiDon == LoaiDon.GiaoHang)
                throw new BusinessException("Chưa hỗ trợ thanh toán đơn giao hàng.");
            if (don.ChiTiet.Any(c => c.TrangThai == TrangThaiDong.ChoCan))
                throw new BusinessException("Còn món chờ cân, hãy cân hoặc xoá trước khi tính tiền.");

            var (phi, vat, truocCoc) = QuyTacDon.TinhPhi(don.TamTinh, 0, don.LoaiDon, _cauHinh.Get());
            var tong = Math.Max(truocCoc - don.TienCoc, 0);

            if (don.TrangThai != TrangThaiDon.ChoThanhToan)
            {
                don.TrangThai = TrangThaiDon.ChoThanhToan;
                _res.Update(don);
                if (don.MaBan != null) _ban.UpdateTrangThai(don.MaBan.Value, TrangThaiBan.ChoThanhToan);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
            }
            giaoDich.Complete();
            return new TamTinhModel
            {
                MaDon = maDon, TamTinh = don.TamTinh, PhiPhucVu = phi, VAT = vat,
                TienCoc = don.TienCoc, TongThanhToan = tong
            };
        }

        public void Huy(HuyDonModel model, int maNV)
        {
            using var giaoDich = _giaoDich.BatDau();
            var don = QuyTacDon.LayDangMo(_res, model.MaDon);
            if (don.LoaiDon == LoaiDon.GiaoHang)
                throw new BusinessException("Đơn giao hàng hủy ở chức năng Giao hàng.");
            var chuaHuy = don.ChiTiet.Where(c => c.TrangThai != TrangThaiDong.DaHuy).ToList();
            if (chuaHuy.Any(c => c.TrangThai is not (TrangThaiDong.ChoCan or TrangThaiDong.ChuaGui)))
                throw new BusinessException("Đơn đã có món gửi bếp hoặc đã ra món. Hãy hủy từng món trước.");

            // Món đã cân nhưng chưa gửi thì trả hải sản về kho trước khi xoá
            foreach (var dong in chuaHuy.Where(c => c.SoGram != null))
                _kho.HoanKho(dong.MaCTDon, false, maNV);
            foreach (var dong in chuaHuy.Where(c => c.MaCTDonCha == null))
                _res.DeleteDong(dong.MaCTDon);

            var banGop = _res.GetGop(don.MaDon);
            don.TrangThai = TrangThaiDon.DaHuy;
            don.LyDoHuy = model.LyDo;
            _res.Update(don);

            var trangThaiBan = model.KhachBoVe ? TrangThaiBan.CanDon : TrangThaiBan.Trong;
            foreach (var maBan in banGop.Select(d => d.MaBan).Append(don.MaBan).Where(m => m != null))
                _ban.UpdateTrangThai(maBan!.Value, trangThaiBan);
            if (don.MaPDB != null) _datBan.NhaGiu(don.MaPDB.Value);

            _nhatKy.Ghi(maNV, "Hủy đơn", "Don", don.MaDon, sau: new { model.LyDo, model.KhachBoVe });
            _realtime.GuiTatCa(SuKien.BanThayDoi);
            giaoDich.Complete();
        }

        public DonModel ChuyenBan(ChuyenBanModel model, int maNV)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var don = LayDonTaiQuan(model.MaDon);
                var dich = LayBan(model.MaBanDich);
                if (dich.TrangThai != TrangThaiBan.Trong)
                    throw new BusinessException("Bàn đích không trống. Hãy dùng Gộp bàn.");

                var maBanCu = don.MaBan!.Value;
                var tenBanCu = don.TenBan;
                don.MaBan = dich.MaBan;
                _res.Update(don);
                _ban.UpdateTrangThai(dich.MaBan, don.TrangThai == TrangThaiDon.ChoThanhToan ? TrangThaiBan.ChoThanhToan : TrangThaiBan.DangPhucVu);
                _ban.UpdateTrangThai(maBanCu, TrangThaiBan.CanDon);

                _nhatKy.Ghi(maNV, "Chuyển bàn", "Don", don.MaDon, new { Ban = tenBanCu }, new { Ban = dich.TenBan });
                BaoThayDoi();
                giaoDich.Complete();
            }
            return GetById(model.MaDon);
        }

        public DonModel GopBan(GopBanModel model, int maNV)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var chinh = LayDonTaiQuan(model.MaDonChinh);
                foreach (var maBan in model.MaBanPhu.Distinct())
                {
                    var phu = _res.GetByBan(maBan) ?? throw new BusinessException($"Bàn mã {maBan} không có đơn đang phục vụ.");
                    if (phu.MaDon == chinh.MaDon)
                        throw new BusinessException("Bàn đã nằm trong đơn chính.");

                    foreach (var dong in phu.ChiTiet)
                    {
                        dong.MaDon = chinh.MaDon;
                        _res.UpdateDong(dong);
                    }
                    // Các bàn đã gộp vào đơn phụ trước đó chuyển theo sang đơn chính
                    foreach (var con in _res.GetGop(phu.MaDon))
                    {
                        con.MaDonGop = chinh.MaDon;
                        _res.Update(con);
                    }
                    chinh.TienCoc += phu.TienCoc;
                    chinh.SoKhach = (chinh.SoKhach ?? 0) + (phu.SoKhach ?? 0);
                    phu.TienCoc = 0;
                    phu.MaDonGop = chinh.MaDon;
                    phu.TrangThai = TrangThaiDon.DaGop;
                    _res.Update(phu);
                    _ban.UpdateTrangThai(phu.MaBan!.Value, TrangThaiBan.DangPhucVu);
                }
                chinh.TrangThai = TrangThaiDon.DangAn;
                _res.Update(chinh);
                _ban.UpdateTrangThai(chinh.MaBan!.Value, TrangThaiBan.DangPhucVu);

                _nhatKy.Ghi(maNV, "Gộp bàn", "Don", chinh.MaDon, sau: new { model.MaBanPhu });
                BaoThayDoi();
                giaoDich.Complete();
            }
            return GetById(model.MaDonChinh);
        }

        public DonModel TachBan(TachBanModel model, int maNV)
        {
            int maDonDich;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var nguon = LayDonTaiQuan(model.MaDon);
                var dich = LayBan(model.MaBanDich);

                if (model.Dong.Select(d => d.MaCTDon).Distinct().Count() != model.Dong.Count)
                    throw new BusinessException("Một dòng món chỉ chọn một lần.");
                var chon = model.Dong.Select(yc =>
                {
                    var dong = nguon.ChiTiet.FirstOrDefault(c => c.MaCTDon == yc.MaCTDon && c.TrangThai != TrangThaiDong.DaHuy)
                        ?? throw new BusinessException("Món cần tách không thuộc đơn này hoặc đã hủy.");
                    if (dong.MaCTDonCha != null)
                        throw new BusinessException("Món thuộc combo: chỉ tách được cả combo.");
                    if (yc.SoLuong > dong.SoLuong)
                        throw new BusinessException($"{dong.TenMon}: số lượng tách lớn hơn số đang có.");
                    if (yc.SoLuong < dong.SoLuong && dong.KieuGia != KieuGia.CoDinh)
                        throw new BusinessException($"{dong.TenMon}: chỉ chuyển được nguyên dòng.");
                    return (Dong: dong, yc.SoLuong);
                }).ToList();

                var soDongGoc = nguon.ChiTiet.Count(c => c.MaCTDonCha == null && c.TrangThai != TrangThaiDong.DaHuy);
                if (chon.Count == soDongGoc && chon.All(c => c.SoLuong == c.Dong.SoLuong))
                    throw new BusinessException("Bạn đang tách toàn bộ món. Hãy dùng Chuyển bàn.");

                var donDich = _res.GetByBan(dich.MaBan);
                if (donDich != null)
                {
                    if (donDich.MaDon == nguon.MaDon)
                        throw new BusinessException("Bàn đích đang cùng đơn với bàn nguồn.");
                    maDonDich = donDich.MaDon;
                    QuyTacDon.GoiThem(_res, _ban, donDich);
                }
                else
                {
                    if (dich.TrangThai != TrangThaiBan.Trong)
                        throw new BusinessException($"Bàn đích đang ở trạng thái {dich.TrangThai}.");
                    maDonDich = _res.Create(new DonModel
                    {
                        LoaiDon = LoaiDon.TaiQuan, MaBan = dich.MaBan, MaNVPhucVu = maNV, TrangThai = TrangThaiDon.DangAn
                    });
                    _ban.UpdateTrangThai(dich.MaBan, TrangThaiBan.DangPhucVu);
                }

                foreach (var (dong, soLuong) in chon)
                {
                    if (soLuong == dong.SoLuong)
                    {
                        foreach (var d in nguon.ChiTiet.Where(c => c.MaCTDonCha == dong.MaCTDon).Append(dong))
                        {
                            d.MaDon = maDonDich;
                            _res.UpdateDong(d);
                        }
                        continue;
                    }

                    // Tách một phần: tạo dòng mới giữ giá, tuỳ chọn và trạng thái bếp
                    var tyLe = (decimal)soLuong / dong.SoLuong;
                    var moi = new ChiTietDonModel
                    {
                        MaDon = maDonDich, MaMon = dong.MaMon, MaPhieuBep = dong.MaPhieuBep, SoLuong = soLuong,
                        DonGia = dong.DonGia, ThanhTien = dong.DonGia * soLuong, GhiChu = dong.GhiChu, TrangThai = dong.TrangThai
                    };
                    moi.MaCTDon = _res.CreateDong(moi);
                    foreach (var t in dong.TuyChon)
                        _res.CreateTuyChon(moi.MaCTDon, t.MaTuyChon, t.SoLuong, t.GiaTai);
                    _kho.ChiaBienDong(dong.MaCTDon, moi.MaCTDon, tyLe, maNV);

                    dong.SoLuong -= soLuong;
                    dong.ThanhTien = dong.DonGia * dong.SoLuong;
                    _res.UpdateDong(dong);
                }

                _nhatKy.Ghi(maNV, "Tách bàn", "Don", nguon.MaDon, sau: new { MaDonDich = maDonDich, model.Dong });
                BaoThayDoi();
                giaoDich.Complete();
            }
            return GetById(maDonDich);
        }

        private BanModel LayBan(int maBan) =>
            _ban.GetById(maBan) ?? throw new BusinessException("Không tìm thấy bàn.", 404);

        private DonModel LayDonTaiQuan(int maDon)
        {
            var don = QuyTacDon.LayDangMo(_res, maDon);
            if (don.LoaiDon != LoaiDon.TaiQuan)
                throw new BusinessException("Chỉ đơn tại quán mới thao tác được với bàn.");
            return don;
        }

        private void BaoThayDoi()
        {
            _realtime.GuiTatCa(SuKien.BanThayDoi);
            _realtime.GuiTatCa(SuKien.BepThayDoi);
        }
    }

    public class GoiMonBLL : IGoiMonBLL
    {
        private readonly IDonDAL _res;
        private readonly IBanDAL _ban;
        private readonly IMonDAL _mon;
        private readonly ITuyChonDAL _tuyChon;
        private readonly IComboDAL _combo;
        private readonly IMatHangDAL _matHang;
        private readonly IDatBanDAL _datBan;
        private readonly INhatKyDAL _nhatKy;
        private readonly IKhoBLL _kho;
        private readonly IHaoHutBLL _haoHut;
        private readonly IThongBaoBLL _thongBao;
        private readonly IRealtime _realtime;
        private readonly IGiaoDich _giaoDich;

        public GoiMonBLL(IDonDAL res, IBanDAL ban, IMonDAL mon, ITuyChonDAL tuyChon, IComboDAL combo, IMatHangDAL matHang,
            IDatBanDAL datBan, INhatKyDAL nhatKy, IKhoBLL kho, IHaoHutBLL haoHut, IThongBaoBLL thongBao,
            IRealtime realtime, IGiaoDich giaoDich)
        {
            _res = res;
            _ban = ban;
            _mon = mon;
            _tuyChon = tuyChon;
            _combo = combo;
            _matHang = matHang;
            _datBan = datBan;
            _nhatKy = nhatKy;
            _kho = kho;
            _haoHut = haoHut;
            _thongBao = thongBao;
            _realtime = realtime;
            _giaoDich = giaoDich;
        }

        public ResponseModel ThucDon(TimKiemMonModel model)
        {
            PhanTrang.ChuanHoa(model);
            model.TrangThai = null;
            return PhanTrang.KetQua(_mon.Search(model, chiMonDangDung: true), model);
        }

        public MonGoiModel ChiTietMon(int maMon)
        {
            var mon = LayMon(maMon);
            return new MonGoiModel
            {
                Mon = mon,
                NhomTuyChon = _tuyChon.GetByMon(maMon),
                Combo = mon.KieuGia == KieuGia.Combo ? _combo.GetByCombo(maMon) : []
            };
        }

        // ---------- Thêm món ----------
        public DonModel ThemMon(ThemMonModel model)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var don = QuyTacDon.LayDangMo(_res, model.MaDon);
                var mon = LayMon(model.MaMon);
                KiemTraDangBan(mon);
                if (don.LoaiDon == LoaiDon.GiaoHang && mon.KieuGia == KieuGia.TheoCan)
                    throw new BusinessException("Đơn giao hàng chưa nhận món theo cân.");

                switch (mon.KieuGia)
                {
                    case KieuGia.Combo:
                        ThemCombo(don, mon, model);
                        break;
                    case KieuGia.TheoCan:
                        // Mỗi con là một dòng chờ cân
                        var tuyChonCan = ChonTuyChon(mon, model.TuyChon);
                        for (var i = 0; i < model.SoLuong; i++)
                            ThemDong(don.MaDon, mon, null, 1, 0, 0, model.GhiChu, TrangThaiDong.ChoCan, tuyChonCan);
                        break;
                    default:
                        var tuyChon = ChonTuyChon(mon, model.TuyChon);
                        _kho.KiemTraDu(mon, tuyChon, model.SoLuong);
                        // Cách chế biến có giá riêng thì thay giá gốc, topping cộng thêm
                        var cheBien = tuyChon.FirstOrDefault(t => t.LoaiNhom == LoaiNhomTuyChon.CheBien);
                        var donGia = (cheBien?.GiaTai > 0 ? cheBien.GiaTai : mon.Gia)
                            + tuyChon.Where(t => t.LoaiNhom == LoaiNhomTuyChon.Topping).Sum(t => t.GiaTai * t.SoLuong);
                        ThemDong(don.MaDon, mon, null, model.SoLuong, donGia, donGia * model.SoLuong, model.GhiChu,
                            mon.KhongQuaBep ? TrangThaiDong.DaRaMon : TrangThaiDong.ChuaGui, tuyChon);
                        break;
                }

                QuyTacDon.GoiThem(_res, _ban, don);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            return _res.GetById(model.MaDon)!;
        }

        private void ThemCombo(DonModel don, MonModel combo, ThemMonModel model)
        {
            var thanhPhan = _combo.GetByCombo(combo.MaMon);
            if (thanhPhan.Count == 0)
                throw new BusinessException("Combo chưa khai báo món thành phần.");
            var nhom = _tuyChon.GetByMon(combo.MaMon);
            var thieu = new List<string>();
            var con = new List<(MonModel Mon, ComboItemModel Item, List<ChiTietTuyChonModel> TuyChon)>();

            foreach (var item in thanhPhan)
            {
                var mon = LayMon(item.MaMon);
                var doi = model.ThayThe.FirstOrDefault(t => t.MaMon == item.MaMon);
                if (doi != null)
                {
                    var luaChon = nhom.FirstOrDefault(n => n.MaNhomTC == item.MaNhomThayThe)?.TuyChon
                        .FirstOrDefault(t => t.MaTuyChon == doi.MaTuyChon)
                        ?? throw new BusinessException($"{mon.TenMon}: lựa chọn thay thế không hợp lệ.");
                    mon = LayMon(luaChon.MaMonChon!.Value);
                }

                if (don.LoaiDon == LoaiDon.GiaoHang && mon.KieuGia == KieuGia.TheoCan)
                    throw new BusinessException("Đơn giao hàng chưa nhận combo có món theo cân.");
                var soPhan = item.SoLuong * model.SoLuong;
                var tuyChon = MacDinh(mon);
                var lyDo = LyDoKhongBan(mon, tuyChon, soPhan);
                if (lyDo != null)
                {
                    if (item.LaMonChinh) throw new BusinessException($"Không gọi được combo: {lyDo}");
                    var goiY = nhom.FirstOrDefault(n => n.MaNhomTC == item.MaNhomThayThe)?.TuyChon
                        .Where(t => t.TrangThai == TrangThaiMon.DangBan)
                        .Select(t => $"{t.TenTuyChon} (maTuyChon {t.MaTuyChon})").ToList();
                    thieu.Add(goiY is { Count: > 0 }
                        ? $"{lyDo} Món {item.MaMon} có thể thay bằng: {string.Join(", ", goiY)}."
                        : $"{lyDo} Không có món thay thế.");
                    continue;
                }
                con.Add((mon, item, tuyChon));
            }
            if (thieu.Count > 0)
                throw new BusinessException(string.Join(" ", thieu), 409);

            var cha = ThemDong(don.MaDon, combo, null, model.SoLuong, combo.Gia, combo.Gia * model.SoLuong, model.GhiChu,
                TrangThaiDong.ChuaGui, []);
            foreach (var (mon, item, tuyChon) in con)
            {
                var soPhan = item.SoLuong * model.SoLuong;
                if (mon.KieuGia == KieuGia.TheoCan)
                    for (var i = 0; i < soPhan; i++)
                        ThemDong(don.MaDon, mon, cha, 1, 0, 0, null, TrangThaiDong.ChoCan, tuyChon);
                else
                    ThemDong(don.MaDon, mon, cha, soPhan, 0, 0, null,
                        mon.KhongQuaBep ? TrangThaiDong.DaRaMon : TrangThaiDong.ChuaGui, tuyChon);
            }
            QuyTacDon.CapNhatCombo(_res, don.MaDon);
        }

        private int ThemDong(int maDon, MonModel mon, int? maCha, int soLuong, decimal donGia, decimal thanhTien,
            string? ghiChu, string trangThai, List<ChiTietTuyChonModel> tuyChon)
        {
            var ma = _res.CreateDong(new ChiTietDonModel
            {
                MaDon = maDon, MaMon = mon.MaMon, MaCTDonCha = maCha, SoLuong = soLuong, DonGia = donGia,
                ThanhTien = thanhTien, GhiChu = PhanTrang.RongThanhNull(ghiChu), TrangThai = trangThai
            });
            foreach (var t in tuyChon)
                _res.CreateTuyChon(ma, t.MaTuyChon, t.SoLuong, t.GiaTai);
            return ma;
        }

        private static ChiTietTuyChonModel Chon(NhomTuyChonModel nhom, TuyChonModel t, int soLuong, bool theoCan) => new()
        {
            MaTuyChon = t.MaTuyChon, TenTuyChon = t.TenTuyChon, LoaiNhom = nhom.LoaiNhom, SoLuong = soLuong,
            // Món theo cân tính theo giá/kg nên cách chế biến không cộng tiền
            GiaTai = theoCan && nhom.LoaiNhom == LoaiNhomTuyChon.CheBien ? 0 : t.GiaCong,
            MaMatHang = t.MaMatHang, SoLuongTru = t.SoLuongTru
        };

        // Món con của combo dùng cách chế biến mặc định, không chọn topping
        private List<ChiTietTuyChonModel> MacDinh(MonModel mon) => _tuyChon.GetByMon(mon.MaMon)
            .Where(n => n.LoaiNhom == LoaiNhomTuyChon.CheBien)
            .SelectMany(n => n.TuyChon.Where(t => t.LaMacDinh).Select(t => Chon(n, t, 1, mon.KieuGia == KieuGia.TheoCan)))
            .ToList();

        private List<ChiTietTuyChonModel> ChonTuyChon(MonModel mon, List<ChonTuyChonModel> yeuCau)
        {
            var nhom = _tuyChon.GetByMon(mon.MaMon).Where(n => n.LoaiNhom != LoaiNhomTuyChon.MonCombo).ToList();
            var tatCa = nhom.SelectMany(n => n.TuyChon).Select(t => t.MaTuyChon).ToHashSet();
            if (yeuCau.Any(y => !tatCa.Contains(y.MaTuyChon)) || yeuCau.Select(y => y.MaTuyChon).Distinct().Count() != yeuCau.Count)
                throw new BusinessException("Tuỳ chọn không thuộc món này hoặc bị chọn trùng.");

            var ketQua = new List<ChiTietTuyChonModel>();
            foreach (var n in nhom)
            {
                var chon = n.TuyChon.Join(yeuCau, t => t.MaTuyChon, y => y.MaTuyChon, (t, y) => (TuyChon: t, y.SoLuong)).ToList();
                var cheBien = n.LoaiNhom == LoaiNhomTuyChon.CheBien;
                if (cheBien && chon.Count == 0)
                    chon = n.TuyChon.Where(t => t.LaMacDinh).Select(t => (TuyChon: t, SoLuong: 1)).ToList();

                if (chon.Count < n.SoChonToiThieu || chon.Count > n.SoChonToiDa)
                    throw new BusinessException($"Nhóm \"{n.TenNhom}\" phải chọn từ {n.SoChonToiThieu} đến {n.SoChonToiDa} mục.");
                var het = chon.FirstOrDefault(c => c.TuyChon.TrangThai == TrangThaiMon.Het).TuyChon;
                if (het != null)
                    throw new BusinessException($"\"{het.TenTuyChon}\" đã hết.");
                ketQua.AddRange(chon.Select(c => Chon(n, c.TuyChon, cheBien ? 1 : c.SoLuong, mon.KieuGia == KieuGia.TheoCan)));
            }
            return ketQua;
        }

        private MonModel LayMon(int maMon) =>
            _mon.GetById(maMon) ?? throw new BusinessException("Không tìm thấy món.", 404);

        private static void KiemTraDangBan(MonModel mon)
        {
            if (mon.TrangThai is TrangThaiMon.TamNgung or TrangThaiMon.DaXoa || mon.NhomAn)
                throw new BusinessException($"Món {mon.TenMon} đang tạm ngưng bán.");
            if (mon.HetHang)
                throw new BusinessException($"Món {mon.TenMon} đã hết.");
        }

        // Dùng cho món con của combo: trả lý do thay vì báo lỗi ngay, để gợi ý món thay
        private string? LyDoKhongBan(MonModel mon, List<ChiTietTuyChonModel> tuyChon, int soPhan)
        {
            try
            {
                KiemTraDangBan(mon);
                if (mon.KieuGia == KieuGia.CoDinh) _kho.KiemTraDu(mon, tuyChon, soPhan);
                return null;
            }
            catch (BusinessException e)
            {
                return e.Message;
            }
        }


        // ---------- Sửa, xoá món chưa gửi ----------
        public DonModel SuaMon(SuaMonModel model)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var (don, dong) = QuyTacDon.LayDong(_res, model.MaCTDon);
                maDon = don.MaDon;
                if (dong.MaCTDonCha != null || dong.TrangThai is not (TrangThaiDong.ChuaGui or TrangThaiDong.ChoCan))
                    throw new BusinessException("Chỉ sửa được món chưa gửi bếp (món trong combo sửa theo combo).");
                if (model.SoLuong != dong.SoLuong)
                {
                    if (dong.KieuGia != KieuGia.CoDinh)
                        throw new BusinessException("Món theo cân và combo không đổi số lượng. Hãy xoá hoặc gọi thêm.");
                    _kho.KiemTraDu(LayMon(dong.MaMon), dong.TuyChon, model.SoLuong);
                    dong.SoLuong = model.SoLuong;
                    dong.ThanhTien = dong.DonGia * model.SoLuong;
                }
                dong.GhiChu = PhanTrang.RongThanhNull(model.GhiChu);
                _res.UpdateDong(dong);
                giaoDich.Complete();
            }
            return _res.GetById(maDon)!;
        }

        public DonModel XoaMon(int maCTDon, int maNV)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var (don, dong) = QuyTacDon.LayDong(_res, maCTDon);
                maDon = don.MaDon;
                if (dong.MaCTDonCha != null)
                    throw new BusinessException("Món thuộc combo: hãy xoá cả combo.");
                var con = don.ChiTiet.Where(c => c.MaCTDonCha == maCTDon).ToList();
                var daGui = con.Count > 0
                    ? con.Any(c => c.MaPhieuBep != null || c.TrangThai == TrangThaiDong.DaHuy)
                    : dong.TrangThai is not (TrangThaiDong.ChuaGui or TrangThaiDong.ChoCan);
                if (daGui)
                    throw new BusinessException("Món đã gửi bếp hoặc đã ra món, hãy dùng Hủy món và ghi lý do.");

                foreach (var d in con.Append(dong).Where(d => d.SoGram != null))
                    _kho.HoanKho(d.MaCTDon, false, maNV);
                _res.DeleteDong(maCTDon);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            return _res.GetById(maDon)!;
        }

        // ---------- Cân ----------
        // Tính thử để báo khách, chưa lưu gì
        public ChiTietDonModel TinhTien(CanModel model)
        {
            var (_, dong) = QuyTacDon.LayDong(_res, model.MaCTDon);
            TinhGia(dong, model.SoGram);
            dong.SoGram = model.SoGram;
            return dong;
        }

        private MonModel TinhGia(ChiTietDonModel dong, int soGram)
        {
            if (dong.KieuGia != KieuGia.TheoCan)
                throw new BusinessException("Món này không bán theo cân.");
            if (dong.TrangThai == TrangThaiDong.DaHuy)
                throw new BusinessException("Món đã hủy.");
            var mon = LayMon(dong.MaMon);
            // Món trong combo đã tính trong giá combo
            if (dong.MaCTDonCha == null)
            {
                if (dong.SoGram == null)
                {
                    if (mon.GiaKg == null)
                        throw new BusinessException($"Món {mon.TenMon} chưa có giá thời giá.");
                    dong.DonGia = mon.GiaKg.Value;
                }
                // Cân lại giữ nguyên giá/kg đã chốt
                dong.ThanhTien = Math.Round(soGram * dong.DonGia / 1000, 0, MidpointRounding.AwayFromZero)
                    + dong.TuyChon.Sum(t => t.GiaTai * t.SoLuong);
            }
            return mon;
        }

        public DonModel Can(CanModel model, int maNV)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var (don, dong) = QuyTacDon.LayDong(_res, model.MaCTDon);
                maDon = don.MaDon;
                var canLai = dong.SoGram != null;
                var gramCu = dong.SoGram ?? 0;
                var conCu = dong.SoCon ?? 0;
                var mon = TinhGia(dong, model.SoGram);
                if (canLai && dong.MaPhieuBep != null && string.IsNullOrWhiteSpace(model.LyDo))
                    throw new BusinessException("Đã gửi bếp: sửa số cân phải ghi lý do.");

                var matHang = _matHang.GetById(mon.MaMatHang!.Value)!;
                dong.SoCon = matHang.DemTheoCon ? (model.SoCon > 0 ? model.SoCon : canLai ? conCu : 1) : null;
                dong.SoGram = model.SoGram;

                if (canLai)
                {
                    _kho.DieuChinhHaiSan(dong.MaCTDon, matHang.MaMatHang, model.SoGram - gramCu, (dong.SoCon ?? 0) - conCu, maNV);
                    _nhatKy.Ghi(maNV, "Sửa số cân", "ChiTietDon", dong.MaCTDon, new { SoGram = gramCu }, new { dong.SoGram, model.LyDo });
                }
                else
                {
                    if (matHang.TonKhaDung <= 0 && don.MaPDB == null)
                        throw new BusinessException($"{matHang.TenMatHang} đã hết hàng khả dụng.");
                    _kho.XuatHaiSan(dong.MaCTDon, matHang.MaMatHang, model.SoGram, dong.SoCon ?? 0, maNV);
                    foreach (var t in dong.TuyChon.Where(t => t.MaMatHang != null))
                    {
                        _matHang.CongTon(t.MaMatHang!.Value, -t.SoLuongTru!.Value * t.SoLuong, 0);
                        _matHang.GhiBienDong(t.MaMatHang.Value, "SALE", -t.SoLuongTru.Value * t.SoLuong, 0, dong.MaCTDon, null, maNV);
                    }
                    if (don.MaPDB != null)
                        _datBan.TruGiu(don.MaPDB.Value, matHang.MaMatHang, model.SoGram, dong.SoCon ?? 0);

                    if (don.LoaiDon == LoaiDon.MangDi)
                        dong.TrangThai = TrangThaiDong.ChuaGui;
                    else
                    {
                        // Khách đã xác nhận cân: gửi bếp ngay
                        dong.MaPhieuBep = _res.CreatePhieuBep(don.MaDon, maNV);
                        dong.TrangThai = TrangThaiDong.Cho;
                    }
                    if (dong.MaCTDonCha == null && mon.NgayGia?.Date != DateTime.Today)
                        _thongBao.GuiVaiTro(VaiTroThongBao.QuanLy, "Giá thời giá", $"Món {mon.TenMon} chưa nhập giá hôm nay, đang dùng giá ngày {mon.NgayGia:dd/MM}.", mon.MaMon);
                    _nhatKy.Ghi(maNV, "Cân hải sản", "ChiTietDon", dong.MaCTDon, sau: new { dong.SoGram, dong.SoCon, dong.DonGia });
                }

                _res.UpdateDong(dong);
                QuyTacDon.CapNhatCombo(_res, don.MaDon);
                QuyTacDon.GoiThem(_res, _ban, don);
                _kho.CanhBaoTon(matHang.MaMatHang);
                _realtime.GuiTatCa(SuKien.BepThayDoi);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            return _res.GetById(maDon)!;
        }

        // ---------- Gửi bếp, hủy, ra món ----------
        public DonModel GuiBep(int maDon, int maNV)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var don = QuyTacDon.LayDangMo(_res, maDon);
                if (don.LoaiDon == LoaiDon.MangDi)
                    throw new BusinessException("Đơn mang đi chỉ gửi bếp sau khi thanh toán.");
                if (don.LoaiDon == LoaiDon.GiaoHang)
                    throw new BusinessException("Đơn giao hàng gửi bếp ở chức năng Giao hàng.");
                if (GuiMonChoBep(don, maNV) == 0)
                    throw new BusinessException("Không có món nào cần gửi bếp.");
                QuyTacDon.GoiThem(_res, _ban, don);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            return _res.GetById(maDon)!;
        }

        // Tạo phiếu bếp cho mọi món chưa gửi và trừ kho. Gọi bên trong giao dịch; trả số món đã gửi
        public int GuiMonChoBep(DonModel don, int maNV)
        {
            var cho = don.ChiTiet.Where(c => c.TrangThai == TrangThaiDong.ChuaGui && c.KieuGia != KieuGia.Combo && !c.KhongQuaBep).ToList();
            if (cho.Count == 0) return 0;

            var maPhieu = _res.CreatePhieuBep(don.MaDon, maNV);
            foreach (var dong in cho)
            {
                dong.MaPhieuBep = maPhieu;
                dong.TrangThai = TrangThaiDong.Cho;
                _res.UpdateDong(dong);
                _kho.XuatNguyenLieu(dong, maNV);
            }
            QuyTacDon.CapNhatCombo(_res, don.MaDon);
            _realtime.GuiTatCa(SuKien.BepThayDoi);
            return cho.Count;
        }

        public DonModel HuyMon(HuyMonModel model, int maNV)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var (don, dong) = QuyTacDon.LayDong(_res, model.MaCTDon);
                maDon = don.MaDon;
                if (dong.MaCTDonCha != null)
                    throw new BusinessException("Món thuộc combo: hãy hủy cả combo.");
                if (dong.TrangThai == TrangThaiDong.DaHuy)
                    throw new BusinessException("Món đã hủy rồi.");

                var con = don.ChiTiet.Where(c => c.MaCTDonCha == dong.MaCTDon && c.TrangThai != TrangThaiDong.DaHuy).ToList();
                if (con.Count == 0 && dong.TrangThai is TrangThaiDong.ChuaGui or TrangThaiDong.ChoCan && dong.SoGram == null)
                    throw new BusinessException("Món chưa gửi bếp thì xoá trực tiếp, không cần hủy.");

                var canBaoBep = false;
                foreach (var d in con.Count > 0 ? con : [dong])
                    canBaoBep |= HuyMotDong(d, model, maNV);

                if (con.Count > 0)
                {
                    dong.TrangThai = TrangThaiDong.DaHuy;
                    dong.LyDoHuy = model.LyDo;
                    dong.BepDaXemHuy = true;
                    _res.UpdateDong(dong);
                }
                QuyTacDon.CapNhatCombo(_res, maDon);

                _nhatKy.Ghi(maNV, "Hủy món", "ChiTietDon", dong.MaCTDon, new { dong.TenMon, dong.SoLuong, dong.ThanhTien }, new { model.LyDo, model.XuLy });
                if (canBaoBep)
                    _realtime.GuiTatCa(SuKien.MonHuy, new { dong.MaCTDon, dong.TenMon, don.TenBan });
                _realtime.GuiTatCa(SuKien.BepThayDoi);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            return _res.GetById(maDon)!;
        }

        // Trả về true nếu bếp cần được báo
        private bool HuyMotDong(ChiTietDonModel dong, HuyMonModel model, int maNV)
        {
            var daCheBien = dong.TrangThai is TrangThaiDong.DangLam or TrangThaiDong.Xong or TrangThaiDong.DaRaMon;
            if (dong.SoGram != null)
            {
                // Hải sản đã cân
                if (daCheBien)
                    throw new BusinessException($"{dong.TenMon}: hải sản đã chế biến, không hủy được.");
                if (model.XuLy is not ("Thả lại bể" or "Hao hụt"))
                    throw new BusinessException("Món theo cân: chọn xuLy là \"Thả lại bể\" hoặc \"Hao hụt\".");
                _kho.HoanKho(dong.MaCTDon, false, maNV);
                if (model.XuLy == "Hao hụt")
                {
                    var matHang = LayMon(dong.MaMon).MaMatHang!.Value;
                    _haoHut.DeXuat(new TaoHaoHutModel
                    {
                        MaMatHang = matHang, SoGram = dong.SoGram.Value, SoCon = dong.SoCon,
                        LyDo = model.LyDoHaoHut ?? "Khác", CachXuLy = model.CachXuLy ?? "Hủy bỏ"
                    }, maNV, kiemTraTon: false);
                }
            }
            else if (!dong.KhongQuaBep && dong.MaPhieuBep != null)
            {
                if (dong.TrangThai == TrangThaiDong.DaRaMon)
                    throw new BusinessException($"{dong.TenMon}: món đã ra, không hủy được.");
                _kho.HoanKho(dong.MaCTDon, daCheBien, maNV);
            }

            var coPhieu = dong.MaPhieuBep != null;
            dong.TrangThai = TrangThaiDong.DaHuy;
            dong.LyDoHuy = model.LyDo;
            dong.BepDaXemHuy = !coPhieu;
            _res.UpdateDong(dong);
            return coPhieu;
        }

        public DonModel RaMon(int maCTDon)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                var (don, dong) = QuyTacDon.LayDongBep(_res, maCTDon);
                maDon = don.MaDon;
                if (don.LoaiDon == LoaiDon.GiaoHang)
                    throw new BusinessException("Đơn giao hàng được giao cho shipper, không ra món từng dòng.");
                if (dong.KieuGia == KieuGia.Combo || dong.TrangThai != TrangThaiDong.Xong)
                    throw new BusinessException("Chỉ đánh dấu ra món khi bếp đã làm xong.");
                dong.TrangThai = TrangThaiDong.DaRaMon;
                _res.UpdateDong(dong);
                QuyTacDon.CapNhatCombo(_res, maDon);
                if (don.LoaiDon == LoaiDon.MangDi && don.TrangThai == TrangThaiDon.DaChot
                    && _res.GetById(maDon)!.ChiTiet.All(c => c.TrangThai is TrangThaiDong.DaRaMon or TrangThaiDong.DaHuy))
                {
                    don.TrangThai = TrangThaiDon.HoanThanh;
                    _res.Update(don);
                }
                _realtime.GuiTatCa(SuKien.BepThayDoi);
                _realtime.GuiTatCa(SuKien.BanThayDoi);
                giaoDich.Complete();
            }
            return _res.GetById(maDon)!;
        }
    }

    public class GiaoHangBLL : IGiaoHangBLL
    {
        private readonly IDonDAL _res;
        private readonly IGoiMonBLL _goiMon;
        private readonly IKhoBLL _kho;
        private readonly INhatKyDAL _nhatKy;
        private readonly IRealtime _realtime;
        private readonly IGiaoDich _giaoDich;

        public GiaoHangBLL(IDonDAL res, IGoiMonBLL goiMon, IKhoBLL kho, INhatKyDAL nhatKy, IRealtime realtime, IGiaoDich giaoDich)
        {
            _res = res;
            _goiMon = goiMon;
            _kho = kho;
            _nhatKy = nhatKy;
            _realtime = realtime;
            _giaoDich = giaoDich;
        }

        public ResponseModel Search(TimKiemGiaoHangModel model)
        {
            PhanTrang.ChuanHoa(model);
            return PhanTrang.KetQua(_res.SearchGiaoHang(model), model);
        }

        public DonModel GetById(int maDon)
        {
            var don = _res.GetById(maDon);
            return don?.LoaiDon == LoaiDon.GiaoHang ? don : throw new BusinessException("Không tìm thấy đơn giao hàng.", 404);
        }

        // Tạo đơn kèm món trong một lần: món nào không gọi được thì không tạo đơn
        public DonModel Create(TaoGiaoHangModel model, int maNV)
        {
            int maDon;
            using (var giaoDich = _giaoDich.BatDau())
            {
                maDon = _res.Create(new DonModel
                {
                    LoaiDon = LoaiDon.GiaoHang, MaNVPhucVu = maNV, TrangThai = TrangThaiDon.MoiNhan,
                    TenKhach = model.TenKhach.Trim(), SDT = model.SDT
                });
                _res.UpdateGiaoHang(maDon, model.DiaChiGiao.Trim(), PhanTrang.RongThanhNull(model.GhiChu));
                foreach (var m in model.Mon)
                    _goiMon.ThemMon(new ThemMonModel
                    {
                        MaDon = maDon, MaMon = m.MaMon, SoLuong = m.SoLuong, GhiChu = m.GhiChu, TuyChon = m.TuyChon, ThayThe = m.ThayThe
                    });
                giaoDich.Complete();
            }
            return GetById(maDon);
        }

        public DonModel GuiBep(int maDon, int maNV)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var don = LayTheoTrangThai(maDon, TrangThaiDon.MoiNhan);
                if (don.ChiTiet.Count == 0)
                    throw new BusinessException("Đơn chưa có món.");
                // Đơn chỉ có đồ uống thì chờ shipper luôn
                don.TrangThai = _goiMon.GuiMonChoBep(don, maNV) > 0 ? TrangThaiDon.DangLam : TrangThaiDon.ChoShipper;
                _res.Update(don);
                giaoDich.Complete();
            }
            return GetById(maDon);
        }

        public DonModel GiaoShipper(GiaoShipperModel model)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var don = LayTheoTrangThai(model.MaDon, TrangThaiDon.ChoShipper);
                _res.UpdateShipper(model);
                foreach (var dong in don.ChiTiet.Where(c => c.TrangThai != TrangThaiDong.DaHuy))
                {
                    dong.TrangThai = TrangThaiDong.DaRaMon;
                    _res.UpdateDong(dong);
                }
                don.TrangThai = TrangThaiDon.ShipperDaLay;
                _res.Update(don);
                _realtime.GuiTatCa(SuKien.BepThayDoi);
                giaoDich.Complete();
            }
            return GetById(model.MaDon);
        }

        public DonModel HoanThanh(int maDon)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var don = LayTheoTrangThai(maDon, TrangThaiDon.ShipperDaLay);
                don.TrangThai = TrangThaiDon.HoanThanh;
                _res.Update(don);
                giaoDich.Complete();
            }
            return GetById(maDon);
        }

        public DonModel Huy(HuyDonModel model, int maNV)
        {
            using (var giaoDich = _giaoDich.BatDau())
            {
                var don = GetById(model.MaDon);
                if (don.TrangThai is not (TrangThaiDon.MoiNhan or TrangThaiDon.DangLam or TrangThaiDon.ChoShipper))
                    throw new BusinessException($"Đơn đang ở trạng thái {don.TrangThai}, không hủy được.");

                var daGuiBep = false;
                foreach (var dong in don.ChiTiet.Where(c => c.TrangThai != TrangThaiDong.DaHuy))
                {
                    // Món đang làm hoặc đã xong thì nguyên liệu tính là hao hụt
                    if (dong.MaPhieuBep != null)
                    {
                        daGuiBep = true;
                        _kho.HoanKho(dong.MaCTDon, dong.TrangThai is TrangThaiDong.DangLam or TrangThaiDong.Xong, maNV);
                    }
                    dong.BepDaXemHuy = dong.MaPhieuBep == null;
                    dong.TrangThai = TrangThaiDong.DaHuy;
                    dong.LyDoHuy = model.LyDo;
                    _res.UpdateDong(dong);
                }
                don.TrangThai = TrangThaiDon.DaHuy;
                don.LyDoHuy = model.LyDo;
                _res.Update(don);

                _nhatKy.Ghi(maNV, "Hủy đơn", "Don", don.MaDon, sau: new { model.LyDo });
                if (daGuiBep)
                    _realtime.GuiTatCa(SuKien.MonHuy, new { don.MaDon, don.TenKhach });
                _realtime.GuiTatCa(SuKien.BepThayDoi);
                giaoDich.Complete();
            }
            return GetById(model.MaDon);
        }

        private DonModel LayTheoTrangThai(int maDon, string trangThai)
        {
            var don = GetById(maDon);
            return don.TrangThai == trangThai ? don
                : throw new BusinessException($"Đơn đang ở trạng thái {don.TrangThai}, cần trạng thái {trangThai}.");
        }
    }
}
