using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class MatHangModel : DongPhanTrang
    {
        public int MaMatHang { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên mặt hàng."), StringLength(150)]
        public string TenMatHang { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng chọn loại mặt hàng.")]
        public string LoaiMatHang { get; set; } = string.Empty;
        [StringLength(20)]
        public string? DonViKho { get; set; }
        [StringLength(20)]
        public string? DonViNhap { get; set; }
        public decimal HeSoQuyDoi { get; set; } = 1;
        public bool DemTheoCon { get; set; }
        public decimal TonSo { get; set; }
        public int TonSoCon { get; set; }
        [Range(0, 1000000)]
        public decimal TonToiThieu { get; set; }
        [Range(0, 100)]
        public decimal? NguongHut { get; set; }
        public decimal? CoSoConMoiKg { get; set; }
        public decimal GiaVonBQ { get; set; }
        public decimal DangGiu { get; set; }
        public int SoConDangGiu { get; set; }
        public decimal TonKhaDung => TonSo - DangGiu;
    }

    public class TimKiemMatHangModel : TimKiemModel
    {
        public string? LoaiMatHang { get; set; }
        public bool DuoiTonToiThieu { get; set; }
    }

    public class NhaCungCapModel : DongPhanTrang
    {
        public int MaNCC { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên nhà cung cấp."), StringLength(150)]
        public string TenNCC { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại."), RegularExpression(@"^\+?\d{8,14}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string SDT { get; set; } = string.Empty;
        [StringLength(255)]
        public string? DiaChi { get; set; }
        [StringLength(500)]
        public string? MatHangCungCap { get; set; }
        [StringLength(500)]
        public string? GhiChu { get; set; }
    }

    public class ChiTietPhieuNhapModel
    {
        [Range(1, int.MaxValue)]
        public int MaMatHang { get; set; }
        public string? TenMatHang { get; set; }
        // Cân nhà cung cấp báo (tham khảo, để thấy chênh lệch)
        public decimal? SoLuongBao { get; set; }
        [Range(0.001, 1000000, ErrorMessage = "Số lượng thực nhận phải lớn hơn 0.")]
        public decimal SoLuongThucNhan { get; set; }
        public int? SoCon { get; set; }
        [Range(0, 1000000000)]
        public decimal DonGia { get; set; }
    }

    public class TaoPhieuNhapModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhà cung cấp.")]
        public int MaNCC { get; set; }
        [StringLength(500)]
        public string? GhiChu { get; set; }
        [Required, MinLength(1, ErrorMessage = "Phiếu nhập phải có ít nhất một mặt hàng.")]
        public List<ChiTietPhieuNhapModel> ChiTiet { get; set; } = [];
    }

    public class PhieuNhapModel : DongPhanTrang
    {
        public int MaPN { get; set; }
        public int MaNCC { get; set; }
        public string TenNCC { get; set; } = string.Empty;
        public int MaNV { get; set; }
        public string TenNhanVien { get; set; } = string.Empty;
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }
        public string? GhiChu { get; set; }
        public List<ChiTietPhieuNhapModel>? ChiTiet { get; set; }
    }

    public class TimKiemPhieuNhapModel : TimKiemModel
    {
        public int? MaNCC { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
    }

    public class PhieuHaoHutModel : DongPhanTrang
    {
        public int MaPHH { get; set; }
        public int MaMatHang { get; set; }
        public string TenMatHang { get; set; } = string.Empty;
        public decimal SoLuong { get; set; }
        public int? SoCon { get; set; }
        public string LyDo { get; set; } = string.Empty;
        public string CachXuLy { get; set; } = string.Empty;
        public int MaNVLap { get; set; }
        public string NguoiLap { get; set; } = string.Empty;
        public int? MaNVDuyet { get; set; }
        public string? NguoiDuyet { get; set; }
        public DateTime ThoiGian { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public decimal GiaTri { get; set; }
    }

    public class TaoHaoHutModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn mặt hàng.")]
        public int MaMatHang { get; set; }
        [Range(1, 1000000, ErrorMessage = "Số gram phải lớn hơn 0.")]
        public int SoGram { get; set; }
        [Range(0, 10000)]
        public int? SoCon { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn lý do.")]
        public string LyDo { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng chọn cách xử lý.")]
        public string CachXuLy { get; set; } = string.Empty;
    }

    public class TimKiemHaoHutModel : TimKiemModel
    {
        public string? TrangThai { get; set; }
    }

    public class SuaPhieuNhapModel : TaoPhieuNhapModel
    {
        public int MaPN { get; set; }
        [Required(ErrorMessage = "Vui lòng ghi lý do sửa."), StringLength(500)]
        public string LyDo { get; set; } = string.Empty;
    }

    // ---------- Hủy nguyên liệu, đồ uống ----------
    public class HuyKhoModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn mặt hàng.")]
        public int MaMatHang { get; set; }
        [Range(0.001, 1000000, ErrorMessage = "Số lượng phải lớn hơn 0.")]
        public decimal SoLuong { get; set; }
        [Required(ErrorMessage = "Vui lòng ghi lý do."), StringLength(500)]
        public string LyDo { get; set; } = string.Empty;
    }

    public class PhieuHuyKhoModel : DongPhanTrang
    {
        public int MaBD { get; set; }
        public int MaMatHang { get; set; }
        public string TenMatHang { get; set; } = string.Empty;
        public decimal SoLuong { get; set; }
        public string DonViKho { get; set; } = string.Empty;
        public string? LyDo { get; set; }
        public DateTime ThoiGian { get; set; }
        public string? NguoiLap { get; set; }
        public decimal GiaTri { get; set; }
    }

    public class TimKiemHuyKhoModel : TimKiemModel
    {
        public int? MaMatHang { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
    }

    // ---------- Kiểm kê ----------
    public class TaoKiemKeModel
    {
        // "Bể hải sản", "Nguyên liệu chính" hoặc "Đồ uống"
        [Required(ErrorMessage = "Vui lòng chọn loại kiểm kê.")]
        public string LoaiKiemKe { get; set; } = string.Empty;
    }

    public class NhapDongKiemKeModel
    {
        public int MaMatHang { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập số thực tế."), Range(0, 1000000)]
        public decimal? TonThucTe { get; set; }
        [Range(0, 100000)]
        public int? SoConThucTe { get; set; }
        [StringLength(500)]
        public string? GiaiTrinh { get; set; }
    }

    public class CapNhatKiemKeModel
    {
        public int MaPKK { get; set; }
        [Required, MinLength(1, ErrorMessage = "Chưa có dòng nào để lưu.")]
        public List<NhapDongKiemKeModel> ChiTiet { get; set; } = [];
    }

    public class SuaKiemKeModel : CapNhatKiemKeModel
    {
        [Required(ErrorMessage = "Vui lòng ghi lý do sửa."), StringLength(500)]
        public string LyDo { get; set; } = string.Empty;
    }

    public class ChiTietKiemKeModel
    {
        public int MaMatHang { get; set; }
        public string TenMatHang { get; set; } = string.Empty;
        public string DonViKho { get; set; } = string.Empty;
        public bool DemTheoCon { get; set; }
        public decimal? NguongHut { get; set; }
        public decimal GiaVonBQ { get; set; }
        public decimal TonToiThieu { get; set; }
        public decimal TonSo { get; set; }
        public decimal? TonThucTe { get; set; }
        public int? SoConSo { get; set; }
        public int? SoConThucTe { get; set; }
        public string? GiaiTrinh { get; set; }
        public bool DaNhap { get; set; }
        // Số liệu trong kỳ, từ lần chốt trước
        public decimal TonDau { get; set; }
        public decimal Nhap { get; set; }
        public decimal Huy { get; set; }
        public decimal DinhMuc { get; set; }
        public int SoBan { get; set; }
        // Tính sau khi nhập số thực tế
        public decimal? ChenhLech { get; set; }
        public decimal? PhanTramHut { get; set; }
        public decimal? LuongDung { get; set; }
        public decimal? ChiPhi { get; set; }
        public decimal? ThatThoat { get; set; }
        // Có nội dung khi dòng này bắt buộc giải trình
        public string? CanhBao { get; set; }
    }

    public class KiemKeModel : DongPhanTrang
    {
        public int MaPKK { get; set; }
        public string LoaiKiemKe { get; set; } = string.Empty;
        public DateTime Ngay { get; set; }
        public int MaNV { get; set; }
        public string TenNhanVien { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public DateTime? ThoiGianChot { get; set; }
        public List<ChiTietKiemKeModel>? ChiTiet { get; set; }
        public List<string> CanhBao { get; set; } = [];
        // Sau khi chốt: nguyên liệu, đồ uống dưới tồn tối thiểu cần nhập thêm
        public List<string> CanNhapThem { get; set; } = [];
    }

    public class TimKiemKiemKeModel : TimKiemModel
    {
        public string? LoaiKiemKe { get; set; }
        public string? TrangThai { get; set; }
    }
}
