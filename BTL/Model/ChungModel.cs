using System.Text.Json.Serialization;

namespace Model
{
    // Kết quả tìm kiếm có phân trang
    public class ResponseModel
    {
        public long TotalItems { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public object? Data { get; set; }
    }

    public class TimKiemModel
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? TuKhoa { get; set; }
    }

    // Dòng kết quả của thủ tục phân trang
    public abstract class DongPhanTrang
    {
        [JsonIgnore]
        public int RecordCount { get; set; }
    }
}
