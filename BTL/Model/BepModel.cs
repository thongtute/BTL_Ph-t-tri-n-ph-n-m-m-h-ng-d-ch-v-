using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Model
{
    public class DongBepModel
    {
        public int MaCTDon { get; set; }
        [JsonIgnore]
        public int MaPhieuBep { get; set; }
        [JsonIgnore]
        public int SoPhieu { get; set; }
        [JsonIgnore]
        public DateTime ThoiGianGui { get; set; }
        [JsonIgnore]
        public int MaDon { get; set; }
        [JsonIgnore]
        public string LoaiDon { get; set; } = string.Empty;
        [JsonIgnore]
        public string? TenBan { get; set; }
        public int? MaCTDonCha { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public string? Size { get; set; }
        public int SoLuong { get; set; }
        public int? SoGram { get; set; }
        public int? SoCon { get; set; }
        public string? TuyChon { get; set; }
        public string? GhiChu { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public bool BepDaXemHuy { get; set; }
        public string? LyDoHuy { get; set; }
        public int SoPhutCho { get; set; }
        public bool QuaLau { get; set; }
    }

    public class PhieuBepModel
    {
        public int MaPhieuBep { get; set; }
        public int SoPhieu { get; set; }
        public DateTime ThoiGianGui { get; set; }
        public int MaDon { get; set; }
        public string LoaiDon { get; set; } = string.Empty;
        public string? TenBan { get; set; }
        public List<DongBepModel> Mon { get; set; } = [];
    }

    public class TrangThaiMonModel
    {
        public int MaCTDon { get; set; }
        [Required]
        public string TrangThai { get; set; } = string.Empty;
    }

    public class BaoHetModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn món.")]
        public int MaMon { get; set; }
        public bool Het { get; set; }
    }
}
