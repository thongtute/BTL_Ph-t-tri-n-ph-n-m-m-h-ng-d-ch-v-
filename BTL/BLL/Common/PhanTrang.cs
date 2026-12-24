using Model;

namespace BLL.Common
{
    public static class PhanTrang
    {
        // Giữ trang và cỡ trang trong khoảng hợp lệ
        public static void ChuanHoa(TimKiemModel model)
        {
            model.Page = Math.Max(model.Page, 1);
            model.PageSize = model.PageSize is < 1 or > 200 ? 10 : model.PageSize;
            model.TuKhoa = string.IsNullOrWhiteSpace(model.TuKhoa) ? null : model.TuKhoa.Trim();
        }

        public static ResponseModel KetQua<T>(List<T> data, TimKiemModel model) where T : DongPhanTrang => new()
        {
            TotalItems = data.Count > 0 ? data[0].RecordCount : 0,
            Page = model.Page,
            PageSize = model.PageSize,
            Data = data
        };

        public static string? RongThanhNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }
}
