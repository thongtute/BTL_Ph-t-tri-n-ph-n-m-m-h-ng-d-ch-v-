using BLL.Common;
using BLL.interfaces;
using DAL.interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BLL
{
    public partial class DangNhapBLL : IDangNhapBLL
    {
        // NV-HT-03: nhập sai PIN đủ số lần này thì khoá PIN
        private const int SoLanSaiPinToiDa = 3;
        private const string TrangThaiDangLam = "Đang làm";
        private const string SaiTaiKhoan = "Sai tên đăng nhập hoặc mật khẩu.";
        private const string PinDaKhoa = "Mã PIN đã bị khoá. Liên hệ Admin để cấp lại.";

        // Dùng khi không tìm thấy tài khoản, để thời gian phản hồi giống khi sai mật khẩu
        private static readonly string HashGia = BCrypt.Net.BCrypt.HashPassword("khong-co-tai-khoan");

        private readonly INhanVienDAL _res;
        private readonly string _secret;
        private readonly int _soGioHetHan;

        public DangNhapBLL(INhanVienDAL res, IConfiguration configuration)
        {
            _res = res;
            _secret = configuration["AppSettings:Secret"]
                ?? throw new InvalidOperationException("Chưa cấu hình AppSettings:Secret.");
            _soGioHetHan = int.TryParse(configuration["AppSettings:SoGioHetHan"], out var soGio) ? soGio : 8;
        }

        public KetQuaDangNhapModel DangNhap(DangNhapModel model)
        {
            var nhanVien = _res.GetByTenDangNhap(model.TenDangNhap.Trim());
            var dungMatKhau = BCrypt.Net.BCrypt.Verify(model.MatKhau, nhanVien?.MatKhau ?? HashGia);

            // Sai mật khẩu không khoá tài khoản, chỉ giới hạn tần suất ở tầng API
            if (nhanVien == null || !dungMatKhau)
                throw new BusinessException(SaiTaiKhoan, 401);

            KiemTraDangLam(nhanVien);
            return TaoKetQua(nhanVien);
        }

        public KetQuaDangNhapModel DangNhapPin(DangNhapPinModel model)
        {
            var nhanVien = _res.GetById(model.MaNV)
                ?? throw new BusinessException("Sai nhân viên hoặc mã PIN.", 401);
            KiemTraDangLam(nhanVien);

            KiemTraPin(nhanVien, model.MaPIN);
            return TaoKetQua(nhanVien);
        }

        public void QuenMatKhau(QuenMatKhauModel model)
        {
            var nhanVien = _res.GetByTenDangNhap(model.TenDangNhap.Trim())
                ?? throw new BusinessException("Sai tên đăng nhập hoặc mã PIN.", 401);
            KiemTraDangLam(nhanVien);
            KiemTraPin(nhanVien, model.MaPIN);

            var matKhau = BCrypt.Net.BCrypt.HashPassword(model.MatKhauMoi);
            _res.CapNhatBaoMat(nhanVien.MaNV, matKhau, null, nhanVien.MaNV, "Đặt lại mật khẩu");
        }

        public void CapLai(CapLaiModel model, int maNVThucHien)
        {
            var coMatKhau = !string.IsNullOrWhiteSpace(model.MatKhauMoi);
            var coPin = !string.IsNullOrWhiteSpace(model.MaPINMoi);
            if (!coMatKhau && !coPin)
                throw new BusinessException("Nhập mật khẩu mới hoặc mã PIN mới.");

            var nhanVien = _res.GetById(model.MaNV)
                ?? throw new BusinessException("Không tìm thấy nhân viên.", 404);

            var matKhau = coMatKhau ? BCrypt.Net.BCrypt.HashPassword(model.MatKhauMoi) : null;
            var maPin = coPin ? BCrypt.Net.BCrypt.HashPassword(model.MaPINMoi) : null;
            var hanhDong = coMatKhau && coPin ? "Cấp lại mật khẩu và PIN"
                : coMatKhau ? "Cấp lại mật khẩu" : "Cấp lại PIN";
            _res.CapNhatBaoMat(nhanVien.MaNV, matKhau, maPin, maNVThucHien, hanhDong);
        }

        // Dùng chung cho đăng nhập POS và tự đặt lại mật khẩu
        private void KiemTraPin(NhanVienModel nhanVien, string maPin)
        {
            // Ghi nhận lần thử trước khi so PIN, để request đồng thời không vượt quá số lần
            var trangThai = _res.GhiLanThuPin(nhanVien.MaNV, SoLanSaiPinToiDa)
                ?? throw new BusinessException(PinDaKhoa, 403);

            if (!BCrypt.Net.BCrypt.Verify(maPin, nhanVien.MaPIN))
            {
                if (trangThai.KhoaPIN)
                {
                    _res.GhiNhatKy(nhanVien.MaNV, "Khoá PIN", nhanVien.MaNV);
                    throw new BusinessException(PinDaKhoa, 403);
                }
                throw new BusinessException(
                    $"Sai mã PIN. Còn {SoLanSaiPinToiDa - trangThai.SoLanSaiPIN} lần thử.", 401);
            }

            _res.XoaDemSaiPin(nhanVien.MaNV);
        }

        public List<NhanVienPosModel> GetListPos()
        {
            return _res.GetListPos();
        }

        private static void KiemTraDangLam(NhanVienModel nhanVien)
        {
            if (nhanVien.TrangThai != TrangThaiDangLam)
                throw new BusinessException("Tài khoản đã bị khoá hoặc nhân viên đã nghỉ việc.", 403);
        }

        private KetQuaDangNhapModel TaoKetQua(NhanVienModel nhanVien)
        {
            var hetHan = DateTime.UtcNow.AddHours(_soGioHetHan);
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("sub", nhanVien.MaNV.ToString()),
                    new Claim("name", nhanVien.HoTen),
                    new Claim("role", nhanVien.TenVaiTro)
                }),
                Expires = hetHan,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new KetQuaDangNhapModel
            {
                MaNV = nhanVien.MaNV,
                HoTen = nhanVien.HoTen,
                MaVaiTro = nhanVien.MaVaiTro,
                TenVaiTro = nhanVien.TenVaiTro,
                Token = tokenHandler.WriteToken(token),
                HetHan = hetHan
            };
        }
    }
}
