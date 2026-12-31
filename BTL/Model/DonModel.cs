using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Model
{
    public class DonModel : DongPhanTrang
    {
        public int MaDon { get; set; }
        public string LoaiDon { get; set; } = string.Empty;
        public int? MaBan { get; set; }
        public string? TenBan { get; set; }
        public int? MaPDB { get; set; }
        public int? MaDonGop { get; set; }
        public int? SoKhach { get; set; }
        public DateTime GioVao { get; set; }
        public int MaNVPhucVu { get; set; }
        public string? TenNhanVien { get; set; }
        public decimal TienCoc { get; set; }
        public string? TenKhach { get; set; }
        public string? SDT { get; set; }
        public string? LyDoHuy { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public decimal TamTinh { get; set; }
        // Chỉ có ở đơn giao hàng
        public string? DiaChiGiao { get; set; }
        public string? DonViGiao { get; set; }
        public string? TenShipper { get; set; }
        public string? SDTShipper { get; set; }
        public decimal PhiShip { get; set; }
        public string? GhiChu { get; set; }
        public List<string> BanGop { get; set; } = [];
        public List<ChiTietDonModel> ChiTiet { get; set; } = [];
    }

    public class ChiTietTuyChonModel
    {
        [JsonIgnore]
        public int MaCTDon { get; set; }
        public int MaTuyChon { get; set; }
        public string? TenTuyChon { get; set; }
        public string? LoaiNhom { get; set; }
        public int SoLuong { get; set; } = 1;
        public decimal GiaTai { get; set; }
        [JsonIgnore]
        public int? MaMatHang { get; set; }
        [JsonIgnore]
        public decimal? SoLuongTru { get; set; }
    }

    public class ChiTietDonModel
    {
        public int MaCTDon { get; set; }
        public int MaDon { get; set; }
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public string? Size { get; set; }
        public string KieuGia { get; set; } = string.Empty;
        [JsonIgnore]
        public int MaNhom { get; set; }
        public bool KhongQuaBep { get; set; }
        [JsonIgnore]
        public int? MaMatHang { get; set; }
        // Có giá trị khi là món con của một combo
        public int? MaCTDonCha { get; set; }
        public int? MaPhieuBep { get; set; }
        public int SoLuong { get; set; }
        public int? SoGram { get; set; }
        public int? SoCon { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public string? GhiChu { get; set; }
        public string? LyDoHuy { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        [JsonIgnore]
        public bool BepDaXemHuy { get; set; }
        public List<ChiTietTuyChonModel> TuyChon { get; set; } = [];
    }

    public class MangDiModel
    {
        [StringLength(100)]
        public string? TenKhach { get; set; }
        [RegularExpression(@"^\+?\d{8,14}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string? SDT { get; set; }
    }

    public class HuyDonModel
    {
        public int MaDon { get; set; }
        [Required(ErrorMessage = "Vui lòng ghi lý do hủy."), StringLength(500)]
        public string LyDo { get; set; } = string.Empty;
        // true: khách đã ngồi rồi bỏ về (bàn cần dọn); false: mở nhầm bàn (bàn trống)
        public bool KhachBoVe { get; set; }
    }

    public class TamTinhModel
    {
        public int MaDon { get; set; }
        public decimal TamTinh { get; set; }
        public decimal PhiPhucVu { get; set; }
        public decimal VAT { get; set; }
        public decimal TienCoc { get; set; }
        public decimal TongThanhToan { get; set; }
    }


    public class ChonTuyChonModel
    {
        public int MaTuyChon { get; set; }
        [Range(1, 20)]
        public int SoLuong { get; set; } = 1;
    }

    // Đổi món phụ của combo sang lựa chọn trong nhóm thay thế (khách đã đồng ý)
    public class ThayTheModel
    {
        public int MaMon { get; set; }
        public int MaTuyChon { get; set; }
    }

    public class ThemMonModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn đơn.")]
        public int MaDon { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn món.")]
        public int MaMon { get; set; }
        [Range(1, 100, ErrorMessage = "Số lượng từ 1 đến 100.")]
        public int SoLuong { get; set; } = 1;
        [StringLength(500)]
        public string? GhiChu { get; set; }
        public List<ChonTuyChonModel> TuyChon { get; set; } = [];
        public List<ThayTheModel> ThayThe { get; set; } = [];
    }

    public class SuaMonModel
    {
        public int MaCTDon { get; set; }
        [Range(1, 100, ErrorMessage = "Số lượng từ 1 đến 100.")]
        public int SoLuong { get; set; } = 1;
        [StringLength(500)]
        public string? GhiChu { get; set; }
    }

    public class CanModel
    {
        public int MaCTDon { get; set; }
        [Range(1, 200000, ErrorMessage = "Số gram phải lớn hơn 0.")]
        public int SoGram { get; set; }
        [Range(0, 1000)]
        public int? SoCon { get; set; }
        // Bắt buộc khi sửa số cân sau khi đã gửi bếp
        [StringLength(500)]
        public string? LyDo { get; set; }
    }

    public class HuyMonModel
    {
        public int MaCTDon { get; set; }
        [Required(ErrorMessage = "Vui lòng ghi lý do hủy."), StringLength(500)]
        public string LyDo { get; set; } = string.Empty;
        // Món theo cân chưa chế biến: "Thả lại bể" hoặc "Hao hụt"
        public string? XuLy { get; set; }
        // Khi chọn Hao hụt: Chết / Yếu / Khác, và Tận dụng / Hủy bỏ
        public string? LyDoHaoHut { get; set; }
        public string? CachXuLy { get; set; }
    }

    // ---------- Giao hàng ----------
    public class MonGiaoModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn món.")]
        public int MaMon { get; set; }
        [Range(1, 100, ErrorMessage = "Số lượng từ 1 đến 100.")]
        public int SoLuong { get; set; } = 1;
        [StringLength(500)]
        public string? GhiChu { get; set; }
        public List<ChonTuyChonModel> TuyChon { get; set; } = [];
        public List<ThayTheModel> ThayThe { get; set; } = [];
    }

    public class TaoGiaoHangModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên khách."), StringLength(100)]
        public string TenKhach { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại."), RegularExpression(@"^\+?\d{8,14}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string SDT { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao."), StringLength(255)]
        public string DiaChiGiao { get; set; } = string.Empty;
        [StringLength(500)]
        public string? GhiChu { get; set; }
        [Required, MinLength(1, ErrorMessage = "Đơn phải có ít nhất một món.")]
        public List<MonGiaoModel> Mon { get; set; } = [];
    }

    public class GiaoShipperModel
    {
        public int MaDon { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập đơn vị giao hàng."), StringLength(100)]
        public string DonViGiao { get; set; } = string.Empty;
        [StringLength(100)]
        public string? TenShipper { get; set; }
        [RegularExpression(@"^\+?\d{8,14}$", ErrorMessage = "Số điện thoại shipper không hợp lệ.")]
        public string? SDTShipper { get; set; }
        [Range(0, 100000000)]
        public decimal PhiShip { get; set; }
    }

    public class TimKiemGiaoHangModel : TimKiemModel
    {
        public string? TrangThai { get; set; }
    }

    public class MonGoiModel
    {
        public MonModel Mon { get; set; } = new();
        public List<NhomTuyChonModel> NhomTuyChon { get; set; } = [];
        public List<ComboItemModel> Combo { get; set; } = [];
    }
}
