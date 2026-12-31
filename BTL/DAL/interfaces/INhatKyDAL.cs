namespace DAL.interfaces
{
    public interface INhatKyDAL
    {
        void Ghi(int maNV, string hanhDong, string doiTuong, int? maDoiTuong, object? truoc = null, object? sau = null);
    }
}
