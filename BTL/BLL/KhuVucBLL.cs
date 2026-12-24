using BLL.Common;
using BLL.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    public class KhuVucBLL : IKhuVucBLL
    {
        private readonly IKhuVucDAL _res;
        public KhuVucBLL(IKhuVucDAL res) => _res = res;

        public ResponseModel Search(TimKiemKhuVucModel model)
        {
            PhanTrang.ChuanHoa(model);
            return PhanTrang.KetQua(_res.Search(model), model);
        }

        public KhuVucModel GetById(int maKV) =>
            _res.GetById(maKV) ?? throw new BusinessException("Không tìm thấy khu vực.", 404);

        public KhuVucModel Create(KhuVucModel model)
        {
            ChuanHoa(model);
            model.MaKV = _res.Create(model);
            return model;
        }

        public KhuVucModel Update(KhuVucModel model)
        {
            var cu = GetById(model.MaKV);
            model.TrangThai ??= cu.TrangThai;
            ChuanHoa(model);
            if (cu.TrangThai != TrangThaiKhuVuc.NgungDung && model.TrangThai == TrangThaiKhuVuc.NgungDung)
                KiemTraNgungDung(model.MaKV);
            _res.Update(model);
            return model;
        }

        // Xoá mềm: chuyển Ngưng dùng để giữ lịch sử
        public void Delete(int maKV)
        {
            var khuVuc = GetById(maKV);
            KiemTraNgungDung(maKV);
            khuVuc.TrangThai = TrangThaiKhuVuc.NgungDung;
            _res.Update(khuVuc);
        }

        private void KiemTraNgungDung(int maKV)
        {
            if (_res.DemBanDangPhucVu(maKV) > 0)
                throw new BusinessException("Khu vực còn bàn đang có khách, chưa thể ngưng dùng.");
        }

        private static void ChuanHoa(KhuVucModel model)
        {
            model.TenKV = model.TenKV.Trim();
            model.TrangThai ??= TrangThaiKhuVuc.DangDung;
            if (model.TrangThai is not (TrangThaiKhuVuc.DangDung or TrangThaiKhuVuc.NgungDung))
                throw new BusinessException("Trạng thái khu vực không hợp lệ.");
        }
    }
}
