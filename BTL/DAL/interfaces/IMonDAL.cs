using Model;

namespace DAL.interfaces
{
    public interface IMonDAL
    {
        List<MonModel> Search(TimKiemMonModel m, bool chiMonDangDung = false);
        MonModel? GetById(int maMon);
        int Create(MonModel m);
        void Update(MonModel m);
        void UpdateTrangThai(int maMon, string trangThai);
    }

    public interface ITuyChonDAL
    {
        // Các nhóm của một món, kèm tuỳ chọn trong từng nhóm
        List<NhomTuyChonModel> GetByMon(int maMon);
        NhomTuyChonModel? GetNhom(int maNhomTC);
        int SaveNhom(NhomTuyChonModel m);
        void SaveTuyChon(TuyChonModel m);
        bool DeleteTuyChon(int maTuyChon);
        bool DeleteNhom(int maNhomTC);
    }

    public interface IComboDAL
    {
        List<ComboItemModel> GetByCombo(int maCombo);
        void Update(int maCombo, List<ComboItemModel> chiTiet);
    }

    public interface ICongThucDAL
    {
        List<CongThucModel> GetByMon(int maMon);
        void Update(int maMon, List<CongThucModel> chiTiet);
    }
}
