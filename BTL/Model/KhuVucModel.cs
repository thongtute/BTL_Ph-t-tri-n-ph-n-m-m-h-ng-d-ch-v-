using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class KhuVucModel : DongPhanTrang
    {
        public int MaKV { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên khu vực."), StringLength(100)]
        public string TenKV { get; set; } = string.Empty;
        [StringLength(500)]
        public string? MoTa { get; set; }
        public int ThuTu { get; set; }
        public string? TrangThai { get; set; }
    }

    public class TimKiemKhuVucModel : TimKiemModel
    {
        public string? TrangThai { get; set; }
    }
}
