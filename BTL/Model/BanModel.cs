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
}
