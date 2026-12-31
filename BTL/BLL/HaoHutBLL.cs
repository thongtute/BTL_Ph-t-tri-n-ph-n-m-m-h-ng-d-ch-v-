using BLL.Common;
using BLL.interfaces;
using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;

namespace BLL
{
    // Chỉ có phần đề xuất hao hụt mà chức năng hủy món theo cân cần. Phần còn lại thuộc Kho
    public class HaoHutBLL : IHaoHutBLL
    {
        private const string ChoDuyet = "Chờ duyệt";

        private readonly IHaoHutDAL _res;
        private readonly IMatHangDAL _matHang;
        private readonly INhatKyDAL _nhatKy;
        private readonly IThongBaoBLL _thongBao;
        private readonly IGiaoDich _giaoDich;

        public HaoHutBLL(IHaoHutDAL res, IMatHangDAL matHang, INhatKyDAL nhatKy, IThongBaoBLL thongBao, IGiaoDich giaoDich)
        {
            _res = res;
            _matHang = matHang;
            _nhatKy = nhatKy;
            _thongBao = thongBao;
            _giaoDich = giaoDich;
        }

        private PhieuHaoHutModel GetById(int maPHH) =>
            _res.GetById(maPHH) ?? throw new BusinessException("Không tìm thấy phiếu hao hụt.", 404);

        public int DeXuat(TaoHaoHutModel model, int maNV, bool kiemTraTon = true)
        {
            using var giaoDich = _giaoDich.BatDau();
            var ma = Luu(model, maNV, null, ChoDuyet, kiemTraTon);
            var phieu = GetById(ma);
            _thongBao.GuiVaiTro(VaiTroThongBao.QuanLy, "Hao hụt chờ duyệt",
                $"{phieu.NguoiLap} đề xuất hao hụt {phieu.SoLuong:0.###} kg {phieu.TenMatHang}.", ma);
            _nhatKy.Ghi(maNV, "Đề xuất hao hụt", "PhieuHaoHut", ma, sau: model);
            giaoDich.Complete();
            return ma;
        }

        // Tồn bị trừ ngay khi lập phiếu (kể cả chờ duyệt) để không bán nhầm con đã chết
        private int Luu(TaoHaoHutModel model, int maNVLap, int? maNVDuyet, string trangThai, bool kiemTraTon = true)
        {
            if (model.LyDo is not ("Chết" or "Yếu" or "Hụt cân" or "Khác"))
                throw new BusinessException("Lý do phải là Chết, Yếu, Hụt cân hoặc Khác.");
            if (model.CachXuLy is not ("Tận dụng" or "Hủy bỏ"))
                throw new BusinessException("Cách xử lý phải là Tận dụng hoặc Hủy bỏ.");
            var matHang = _matHang.GetById(model.MaMatHang);
            if (matHang?.LoaiMatHang != LoaiMatHang.HaiSan)
                throw new BusinessException("Phiếu hao hụt này chỉ dùng cho hải sản sống.");
            var kg = model.SoGram / 1000m;
            var soCon = matHang.DemTheoCon ? model.SoCon ?? 0 : 0;
            // Hủy món đã cân thì con hải sản có thật, không chặn kể cả khi tồn sổ đang âm
            if (kiemTraTon && (kg > matHang.TonSo || soCon > matHang.TonSoCon))
                throw new BusinessException($"Số hao hụt lớn hơn tồn ({matHang.TonSo:0.###} kg).");

            var ma = _res.Create(model.MaMatHang, kg, matHang.DemTheoCon ? soCon : null, model.LyDo, model.CachXuLy, maNVLap, maNVDuyet, trangThai);
            _matHang.CongTon(model.MaMatHang, -kg, -soCon);
            return ma;
        }
    }
}
