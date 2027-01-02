using System.ComponentModel.DataAnnotations;

namespace Model
{
    // Đăng nhập trang quản trị
    public class DangNhapModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập tối đa 50 ký tự.")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [StringLength(72, ErrorMessage = "Mật khẩu tối đa 72 ký tự.")]
        public string MatKhau { get; set; } = string.Empty;
    }

    // Đăng nhập trên máy POS dùng chung: chọn tên và nhập PIN
    public class DangNhapPinModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhân viên.")]
        public int MaNV { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã PIN.")]
        [StringLength(10, ErrorMessage = "Mã PIN tối đa 10 ký tự.")]
        public string MaPIN { get; set; } = string.Empty;
    }

    public class KetQuaDangNhapModel
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime HetHan { get; set; }
    }

    // Một dòng trong danh sách chọn tên ở máy POS
    public class NhanVienPosModel
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string TenVaiTro { get; set; } = string.Empty;
    }

    // Nhân viên quên mật khẩu, tự đặt lại bằng PIN cá nhân
    public class QuenMatKhauModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập tối đa 50 ký tự.")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mã PIN.")]
        [StringLength(10, ErrorMessage = "Mã PIN tối đa 10 ký tự.")]
        public string MaPIN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
        [StringLength(72, MinimumLength = 6, ErrorMessage = "Mật khẩu từ 6 đến 72 ký tự.")]
        public string MatKhauMoi { get; set; } = string.Empty;
    }

    // Admin cấp lại mật khẩu và/hoặc PIN; trường bỏ trống thì giữ nguyên
    public class CapLaiModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhân viên.")]
        public int MaNV { get; set; }

        [StringLength(72, MinimumLength = 6, ErrorMessage = "Mật khẩu từ 6 đến 72 ký tự.")]
        public string? MatKhauMoi { get; set; }

        [RegularExpression(@"^\d{4,6}$", ErrorMessage = "Mã PIN gồm 4 đến 6 chữ số.")]
        public string? MaPINMoi { get; set; }
    }

    // Trạng thái PIN sau khi ghi nhận một lần thử
    public class TrangThaiPinModel
    {
        public int SoLanSaiPIN { get; set; }
        public bool KhoaPIN { get; set; }
    }
}
