using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class VaiTroModel
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
    }

    // Một quyền: được làm hành động nào trên màn hình nào
    public class QuyenModel
    {
        [Required(ErrorMessage = "Thiếu màn hình.")]
        public string ManHinh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thiếu hành động.")]
        public string HanhDong { get; set; } = string.Empty;
    }

    // Một màn hình trong danh sách quyền cố định
    public class ManHinhModel
    {
        public string ManHinh { get; set; } = string.Empty;
        public string Ten { get; set; } = string.Empty;
        public string[] HanhDong { get; set; } = [];
    }

    // Admin lưu quyền cho một vai trò (thay toàn bộ quyền cũ)
    public class CapNhatQuyenModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn vai trò.")]
        public int MaVaiTro { get; set; }

        [Required(ErrorMessage = "Thiếu danh sách quyền (gửi [] để bỏ hết).")]
        public List<QuyenModel>? Quyen { get; set; }
    }

    public class KiemTraQuyenModel
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public bool CoQuyen { get; set; }
    }
}
