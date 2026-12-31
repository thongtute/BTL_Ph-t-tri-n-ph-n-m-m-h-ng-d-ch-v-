using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class MonModel : DongPhanTrang
    {
        public int MaMon { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhóm món.")]
        public int MaNhom { get; set; }
        public string? TenNhom { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên món."), StringLength(150)]
        public string TenMon { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng chọn kiểu giá.")]
        public string KieuGia { get; set; } = string.Empty;
        [StringLength(20)]
        public string? Size { get; set; }
        [Range(0, 1000000000)]
        public decimal Gia { get; set; }
        public int? MaMatHang { get; set; }
        public string? TenMatHang { get; set; }
        public bool KhongQuaBep { get; set; }
        [StringLength(500)]
        public string? NguyenLieuPhu { get; set; }
        public int? SoNguoi { get; set; }
        [StringLength(255)]
        public string? HinhAnh { get; set; }
        public string? TrangThai { get; set; }
        // Chỉ đọc: dùng cho màn hình gọi món
        public decimal? GiaKg { get; set; }
        public DateTime? NgayGia { get; set; }
        public decimal? TonKhaDung { get; set; }
        public bool NhomAn { get; set; }
        public bool HetHang => TrangThai == "Hết" || (KieuGia == "Theo cân" && (TonKhaDung ?? 0) <= 0);
    }

    public class TimKiemMonModel : TimKiemModel
    {
        public int? MaNhom { get; set; }
        public string? KieuGia { get; set; }
        public string? TrangThai { get; set; }
    }

    public class NhomMonModel
    {
        public int MaNhom { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên nhóm món."), StringLength(100)]
        public string TenNhom { get; set; } = string.Empty;
        public int ThuTu { get; set; }
        public bool An { get; set; }
    }

    public class TuyChonModel
    {
        public int MaTuyChon { get; set; }
        public int MaNhomTC { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên tuỳ chọn."), StringLength(150)]
        public string TenTuyChon { get; set; } = string.Empty;
        [Range(0, 1000000000)]
        public decimal GiaCong { get; set; }
        public bool LaMacDinh { get; set; }
        public int? MaMatHang { get; set; }
        public decimal? SoLuongTru { get; set; }
        public int? MaMonChon { get; set; }
        public string? TrangThai { get; set; }
    }

    public class NhomTuyChonModel
    {
        public int MaNhomTC { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn món.")]
        public int MaMon { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên nhóm."), StringLength(100)]
        public string TenNhom { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng chọn loại nhóm.")]
        public string LoaiNhom { get; set; } = string.Empty;
        [Range(0, 100)]
        public int SoChonToiThieu { get; set; }
        [Range(0, 100)]
        public int SoChonToiDa { get; set; } = 1;
        public List<TuyChonModel> TuyChon { get; set; } = [];
    }

    public class ComboItemModel
    {
        [Range(1, int.MaxValue)]
        public int MaMon { get; set; }
        public string? TenMon { get; set; }
        public string? Size { get; set; }
        public string? KieuGia { get; set; }
        [Range(1, 100)]
        public int SoLuong { get; set; } = 1;
        public bool LaMonChinh { get; set; } = true;
        public int? MaNhomThayThe { get; set; }
        public int? SoGramGoiY { get; set; }
    }

    public class CapNhatComboModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn combo.")]
        public int MaCombo { get; set; }
        [Required, MinLength(1, ErrorMessage = "Combo phải có ít nhất một món.")]
        public List<ComboItemModel> ChiTiet { get; set; } = [];
    }

    public class CongThucModel
    {
        [Range(1, int.MaxValue)]
        public int MaMatHang { get; set; }
        public string? TenMatHang { get; set; }
        public string? DonViKho { get; set; }
        [Range(0.001, 100000, ErrorMessage = "Định lượng phải lớn hơn 0.")]
        public decimal LuongDungMotPhan { get; set; }
    }

    public class CapNhatCongThucModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn món.")]
        public int MaMon { get; set; }
        [Required]
        public List<CongThucModel> ChiTiet { get; set; } = [];
    }

    public class GiaThoiGiaModel
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public string? Size { get; set; }
        public string TenMatHang { get; set; } = string.Empty;
        public decimal GiaVon { get; set; }
        public decimal? GiaKg { get; set; }
        public decimal? GiaTruoc { get; set; }
        public decimal? LaiGop => GiaKg - GiaVon;
    }

    public class LuuGiaModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn món.")]
        public int MaMon { get; set; }
        [Range(1, 1000000000, ErrorMessage = "Giá/kg phải lớn hơn 0.")]
        public decimal GiaKg { get; set; }
    }
}
