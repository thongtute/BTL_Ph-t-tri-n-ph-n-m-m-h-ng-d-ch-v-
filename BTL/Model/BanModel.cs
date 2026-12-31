using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class BanModel : DongPhanTrang
    {
        public int MaBan { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn khu vực.")]
        public int MaKV { get; set; }
        public string? TenKV { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập mã bàn."), StringLength(50)]
        public string TenBan { get; set; } = string.Empty;
        [Range(1, 1000, ErrorMessage = "Số chỗ phải lớn hơn 0.")]
        public int SoCho { get; set; }
        public string? TrangThai { get; set; }
    }

    public class TimKiemBanModel : TimKiemModel
    {
        public int? MaKV { get; set; }
        public string? TrangThai { get; set; }
        public int? SoCho { get; set; }
    }

    public class BanSoDoModel
    {
        public int MaBan { get; set; }
        public int MaKV { get; set; }
        public string TenKV { get; set; } = string.Empty;
        public string TenBan { get; set; } = string.Empty;
        public int SoCho { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public int? MaDon { get; set; }
        public int? SoKhach { get; set; }
        public DateTime? GioVao { get; set; }
        public string? GopVoiBan { get; set; }
        public decimal? TamTinh { get; set; }
        public int? SoMonChuaRa { get; set; }
        // Giờ của phiếu đặt sớm nhất trong ngày
        public DateTime? GioDat { get; set; }
    }

    public class MoBanModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bàn.")]
        public int MaBan { get; set; }
        [Range(1, 1000, ErrorMessage = "Vui lòng nhập số khách.")]
        public int SoKhach { get; set; }
        // true: vẫn mở dù bàn sắp đến giờ khách đặt
        public bool XacNhan { get; set; }
    }

    public class ChuyenBanModel
    {
        public int MaDon { get; set; }
        public int MaBanDich { get; set; }
    }

    public class GopBanModel
    {
        public int MaDonChinh { get; set; }
        [Required, MinLength(1, ErrorMessage = "Vui lòng chọn bàn cần gộp.")]
        public List<int> MaBanPhu { get; set; } = [];
    }

    public class DongTachModel
    {
        public int MaCTDon { get; set; }
        [Range(1, 100)]
        public int SoLuong { get; set; } = 1;
    }

    public class TachBanModel
    {
        public int MaDon { get; set; }
        public int MaBanDich { get; set; }
        [Required, MinLength(1, ErrorMessage = "Vui lòng chọn món cần tách.")]
        public List<DongTachModel> Dong { get; set; } = [];
    }

    public class GiuHaiSanModel
    {
        [Range(1, int.MaxValue)]
        public int MaMatHang { get; set; }
        public string? TenMatHang { get; set; }
        public int? SoCon { get; set; }
        public int? SoGram { get; set; }
        public string? TrangThai { get; set; }
    }

    public class PhieuDatBanModel : DongPhanTrang
    {
        public int MaPDB { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên khách."), StringLength(100)]
        public string TenKhach { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại."), RegularExpression(@"^\+?\d{8,14}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string SDT { get; set; } = string.Empty;
        [Range(1, 1000, ErrorMessage = "Số khách phải lớn hơn 0.")]
        public int SoKhach { get; set; }
        public DateTime ThoiGianDen { get; set; }
        [StringLength(100)]
        public string? KhuVucMongMuon { get; set; }
        [StringLength(500)]
        public string? GhiChu { get; set; }
        [Range(0, 1000000000)]
        public decimal TienCoc { get; set; }
        public string? HinhThucCoc { get; set; }
        public int? MaCa { get; set; }
        public string? LyDoHuy { get; set; }
        public string? TrangThai { get; set; }
        public List<int> MaBan { get; set; } = [];
        public List<GiuHaiSanModel> GiuHaiSan { get; set; } = [];
    }

    public class TimKiemDatBanModel : TimKiemModel
    {
        public string? TrangThai { get; set; }
        public DateTime? Ngay { get; set; }
    }

    public class CheckInModel
    {
        public int MaPDB { get; set; }
        [Range(1, 1000, ErrorMessage = "Vui lòng nhập số khách thực tế.")]
        public int SoKhach { get; set; }
        // Bỏ trống thì dùng các bàn đã gán trên phiếu
        public List<int> MaBan { get; set; } = [];
    }

    public class HuyDatBanModel
    {
        public int MaPDB { get; set; }
        [Required(ErrorMessage = "Vui lòng ghi lý do hủy."), StringLength(500)]
        public string LyDo { get; set; } = string.Empty;
    }

    public class BanDuocDatModel
    {
        public int MaBan { get; set; }
        public int MaPDB { get; set; }
        public DateTime ThoiGianDen { get; set; }
        public string TenKhach { get; set; } = string.Empty;
    }
}
