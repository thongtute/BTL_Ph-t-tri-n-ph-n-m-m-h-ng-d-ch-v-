using DAL.Helper.interfaces;
using DAL.interfaces;
using Model;
using System.Data;
using System.Text.Json;

namespace DAL
{
    public partial class CauHinhDAL : ICauHinhDAL
    {
        private const CommandType SP = CommandType.StoredProcedure;
        private readonly Idatahelper _dbHelper;
        public CauHinhDAL(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public CauHinhModel Get() => _dbHelper.QueryFirstOrDefault<CauHinhModel>("sp_cauhinh_get", commandType: SP)
            ?? throw new InvalidOperationException("Chưa có dòng cấu hình. Hãy chạy phần P2 trong file SQL.");

        public void Update(CauHinhModel m) => _dbHelper.Execute("sp_cauhinh_update",
            new
            {
                macauhinh = m.MaCauHinh, tenquan = m.TenQuan, logo = m.Logo, mauhoadon = m.MauHoaDon,
                phantramphiphucvu = m.PhanTramPhiPhucVu, phantramvat = m.PhanTramVAT, thoigiangiuban = m.ThoiGianGiuBan,
                nguongnoshow = m.NguongNoShow, thoiluongdungbua = m.ThoiLuongDungBua, nguongmoncholau = m.NguongMonChoLau,
                nguongchenhlechca = m.NguongChenhLechCa, lamtrontien = m.LamTronTien
            }, SP);
    }
}
