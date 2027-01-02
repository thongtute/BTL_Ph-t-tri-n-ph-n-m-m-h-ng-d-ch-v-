using BLL.Common;
using BLL.interfaces;
using DAL.interfaces;
using Model;
using System.Text.Json;

namespace BLL
{
    public partial class PhanQuyenBLL : IPhanQuyenBLL
    {
        private const string VaiTroAdmin = "Admin";
        private const string TrangThaiDangLam = "Đang làm";

        private readonly IPhanQuyenDAL _res;
        public PhanQuyenBLL(IPhanQuyenDAL res)
        {
            _res = res;
        }

        public IReadOnlyList<ManHinhModel> GetDanhMuc() => DanhMucQuyen.TatCa;

        public List<VaiTroModel> GetListVaiTro() => _res.GetListVaiTro();

        public List<QuyenModel> GetByVaiTro(int maVaiTro)
        {
            var vaiTro = TimVaiTro(maVaiTro);
            return vaiTro.TenVaiTro == VaiTroAdmin ? ToanQuyen() : _res.GetByVaiTro(maVaiTro);
        }

        public void Update(CapNhatQuyenModel model, int maNVThucHien)
        {
            var vaiTro = TimVaiTro(model.MaVaiTro);
            if (vaiTro.TenVaiTro == VaiTroAdmin)
                throw new BusinessException("Admin luôn có toàn quyền, không cần phân quyền.");

            var hopLe = ToanQuyen().Select(q => (q.ManHinh, q.HanhDong)).ToHashSet();
            var quyen = new HashSet<(string ManHinh, string HanhDong)>();
            foreach (var q in model.Quyen!)
            {
                if (q == null || !hopLe.Contains((q.ManHinh, q.HanhDong)))
                    throw new BusinessException($"Quyền không có trong danh sách: {q?.ManHinh}.{q?.HanhDong}");
                quyen.Add((q.ManHinh, q.HanhDong));
            }

            var json = JsonSerializer.Serialize(
                quyen.Select(q => new QuyenModel { ManHinh = q.ManHinh, HanhDong = q.HanhDong }));
            _res.Update(model.MaVaiTro, json, maNVThucHien);
        }

        public List<QuyenModel> GetCuaNhanVien(int maNV)
        {
            var nhanVien = _res.KiemTra(maNV, string.Empty, string.Empty);
            if (nhanVien == null || nhanVien.TrangThai != TrangThaiDangLam)
                throw new BusinessException("Tài khoản đã bị khoá hoặc nhân viên đã nghỉ việc.", 403);

            return nhanVien.TenVaiTro == VaiTroAdmin ? ToanQuyen() : _res.GetByVaiTro(nhanVien.MaVaiTro);
        }

        // Đọc CSDL mỗi lần, nên đổi quyền hoặc khoá tài khoản có hiệu lực ngay
        public bool CoQuyen(int maNV, string manHinh, string hanhDong)
        {
            var kiemTra = _res.KiemTra(maNV, manHinh, hanhDong);
            if (kiemTra == null || kiemTra.TrangThai != TrangThaiDangLam)
                return false;

            return kiemTra.TenVaiTro == VaiTroAdmin || kiemTra.CoQuyen;
        }

        private VaiTroModel TimVaiTro(int maVaiTro) =>
            _res.GetListVaiTro().FirstOrDefault(v => v.MaVaiTro == maVaiTro)
                ?? throw new BusinessException("Không tìm thấy vai trò.", 404);

        private static List<QuyenModel> ToanQuyen() =>
            DanhMucQuyen.TatCa
                .SelectMany(m => m.HanhDong.Select(h => new QuyenModel { ManHinh = m.ManHinh, HanhDong = h }))
                .ToList();
    }
}
