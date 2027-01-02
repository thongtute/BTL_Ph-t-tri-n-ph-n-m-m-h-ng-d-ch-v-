namespace Model
{
    public class NhanVienModel
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string SDT { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string MaPIN { get; set; } = string.Empty;
        public int SoLanSaiPIN { get; set; }
        public bool KhoaPIN { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }
}
