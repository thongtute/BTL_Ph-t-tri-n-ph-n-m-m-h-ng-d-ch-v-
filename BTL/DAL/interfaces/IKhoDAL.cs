using Model;

namespace DAL.interfaces
{
    public interface IMatHangDAL
    {
        List<MatHangModel> Search(TimKiemMatHangModel m);
        MatHangModel? GetById(int maMatHang);
        int Create(MatHangModel m);
        void Update(MatHangModel m);
        void Delete(int maMatHang);
        // Số dương là nhập thêm, số âm là xuất; giaVon null thì giữ giá vốn cũ
        void CongTon(int maMatHang, decimal soLuong, int soCon, decimal? giaVon = null);
        void GhiBienDong(int maMatHang, string loai, decimal soLuong, int? soCon, int? maCTDon, int? maPHH, int? maNV, string? ghiChu = null);
    }

    public interface IHaoHutDAL
    {
        List<PhieuHaoHutModel> Search(TimKiemHaoHutModel m);
        PhieuHaoHutModel? GetById(int maPHH);
        int Create(int maMatHang, decimal soLuong, int? soCon, string lyDo, string cachXuLy, int maNVLap, int? maNVDuyet, string trangThai);
        void UpdateTrangThai(int maPHH, string trangThai, int maNVDuyet);
    }
}
