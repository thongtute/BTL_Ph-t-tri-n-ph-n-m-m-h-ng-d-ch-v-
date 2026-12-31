using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class CauHinhModel
    {
        public int MaCauHinh { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên quán."), StringLength(150)]
        public string TenQuan { get; set; } = string.Empty;
        [StringLength(255)]
        public string? Logo { get; set; }
        public string? MauHoaDon { get; set; }
        [Range(0, 100)]
        public decimal PhanTramPhiPhucVu { get; set; }
        [Range(0, 100)]
        public decimal PhanTramVAT { get; set; }
        // Phút: chuyển bàn sang Đã đặt trước giờ đến
        [Range(0, 1440)]
        public int ThoiGianGiuBan { get; set; } = 30;
        // Phút: quá giờ đến thì đánh dấu no-show
        [Range(1, 1440)]
        public int NguongNoShow { get; set; } = 30;
        [Range(15, 1440)]
        public int ThoiLuongDungBua { get; set; } = 120;
        [Range(1, 1440)]
        public int NguongMonChoLau { get; set; } = 20;
        [Range(0, 1000000000)]
        public decimal NguongChenhLechCa { get; set; }
        public bool LamTronTien { get; set; }
    }
}
