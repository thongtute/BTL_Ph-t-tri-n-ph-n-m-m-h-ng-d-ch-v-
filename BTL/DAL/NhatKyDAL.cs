using DAL.Helper.interfaces;
using DAL.interfaces;
using System.Data;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DAL
{
    public class NhatKyDAL : INhatKyDAL
    {
        private static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        private readonly Idatahelper _dbHelper;
        public NhatKyDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public void Ghi(int maNV, string hanhDong, string doiTuong, int? maDoiTuong, object? truoc = null, object? sau = null) =>
            _dbHelper.Execute("sp_nhatky_create", new
            {
                manv = maNV,
                hanhdong = hanhDong,
                doituong = doiTuong,
                madoituong = maDoiTuong,
                truoc = truoc == null ? null : JsonSerializer.Serialize(truoc, Json),
                sau = sau == null ? null : JsonSerializer.Serialize(sau, Json)
            }, CommandType.StoredProcedure);
    }
}
