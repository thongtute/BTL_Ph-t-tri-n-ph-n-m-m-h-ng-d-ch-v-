using Model;

namespace BLL.interfaces
{
    public interface IHaoHutBLL
    {
        // Phiếu chờ duyệt, tạo từ hủy món theo cân
        int DeXuat(TaoHaoHutModel model, int maNV, bool kiemTraTon = true);
    }
}
