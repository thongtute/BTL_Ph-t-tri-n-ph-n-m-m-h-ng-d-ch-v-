using BLL.Common;
using BLL.interfaces;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    public class BanBLL : IBanBLL
    {
        private readonly IBanDAL _res;
        private readonly IKhuVucDAL _khuVuc;
        private readonly IGiaoDich _giaoDich;
        public BanBLL(IBanDAL res, IKhuVucDAL khuVuc, IGiaoDich giaoDich)
        {
            _res = res;
            _khuVuc = khuVuc;
            _giaoDich = giaoDich;
        }

        public ResponseModel Search(TimKiemBanModel model)
        {
            PhanTrang.ChuanHoa(model);
            return PhanTrang.KetQua(_res.Search(model), model);
        }

        public BanModel GetById(int maBan) =>
            _res.GetById(maBan) ?? throw new BusinessException("Không tìm thấy bàn.", 404);

        public BanModel Create(BanModel model)
        {
            model.TenBan = model.TenBan.Trim();
            KiemTraKhuVuc(model.MaKV);
            model.TrangThai = TrangThaiBan.Trong;
            model.MaBan = _res.Create(model);
            return model;
        }

        public BanModel Update(BanModel model)
        {
            using var giaoDich = _giaoDich.BatDau();
            var cu = GetById(model.MaBan);
            model.TenBan = model.TenBan.Trim();
            // API chỉ được đổi giữa Trống và Ngưng dùng, các trạng thái khác do hệ thống chuyển
            var ngung = model.TrangThai == TrangThaiBan.NgungDung;
            var moLai = model.TrangThai == TrangThaiBan.Trong && cu.TrangThai == TrangThaiBan.NgungDung;
            model.TrangThai = ngung ? TrangThaiBan.NgungDung : moLai ? TrangThaiBan.Trong : cu.TrangThai;

            if (model.MaKV != cu.MaKV)
                KiemTraKhuVuc(model.MaKV);
            if ((model.MaKV != cu.MaKV || (ngung && cu.TrangThai != TrangThaiBan.NgungDung)) && DangSuDung(cu))
                throw new BusinessException("Bàn đang có khách hoặc đã đặt, không thể ngưng dùng hay đổi khu vực.");

            _res.Update(model);
            giaoDich.Complete();
            return model;
        }

        public void Delete(int maBan)
        {
            using var giaoDich = _giaoDich.BatDau();
            var ban = GetById(maBan);
            if (DangSuDung(ban))
                throw new BusinessException("Bàn đang có khách hoặc đã đặt, không thể ngưng dùng.");
            _res.UpdateTrangThai(maBan, TrangThaiBan.NgungDung);
            giaoDich.Complete();
        }

        private static bool DangSuDung(BanModel ban) =>
            ban.TrangThai is TrangThaiBan.DangPhucVu or TrangThaiBan.ChoThanhToan or TrangThaiBan.DaDat;

        private void KiemTraKhuVuc(int maKV)
        {
            var khuVuc = _khuVuc.GetById(maKV) ?? throw new BusinessException("Không tìm thấy khu vực.");
            if (khuVuc.TrangThai != TrangThaiKhuVuc.DangDung)
                throw new BusinessException("Khu vực đã ngưng dùng.");
        }
    }
}
