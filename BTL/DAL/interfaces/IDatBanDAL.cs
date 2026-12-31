using Model;

namespace DAL.interfaces
{
    public interface IDatBanDAL
    {
        List<PhieuDatBanModel> Search(TimKiemDatBanModel m);
        PhieuDatBanModel? GetById(int maPDB);
        int Create(PhieuDatBanModel m, int maNV);
        void Update(PhieuDatBanModel m);
        void UpdateTrangThai(int maPDB, string trangThai, string? lyDo = null);
        void SaveBan(int maPDB, List<int> maBan);
        List<BanDuocDatModel> GetTrongKhoang(DateTime tu, DateTime den, int boQua = 0);
        List<PhieuDatBanModel> GetQuaGio(DateTime moc);
        void CreateGiu(int maPDB, GiuHaiSanModel g);
        void DeleteGiu(int maPDB);
        void NhaGiu(int maPDB);
        void TruGiu(int maPDB, int maMatHang, int soGram, int soCon);
        int? GetCaDangMo();
    }
}
