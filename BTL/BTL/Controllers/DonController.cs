using BLL.Common;
using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;
using M = BLL.Common.DanhMucQuyen.ManHinh;
using H = BLL.Common.DanhMucQuyen.HanhDong;

namespace BTL.Controllers
{
    public class DonController : ApiControllerBase
    {
        private readonly IDonBLL _donBusiness;
        public DonController(IDonBLL business) => _donBusiness = business;

        [HttpGet("so-do"), Quyen(M.GoiMon, H.Xem)]
        public IActionResult SoDo([FromQuery] int? maKV) => Ok(_donBusiness.GetSoDo(maKV));

        [HttpGet("get-by-id/{id:int}"), Quyen(M.GoiMon, H.Xem)]
        public IActionResult GetById(int id) => Ok(_donBusiness.GetById(id));

        [HttpGet("get-by-ban/{maBan:int}"), Quyen(M.GoiMon, H.Xem)]
        public IActionResult GetByBan(int maBan) => Ok(_donBusiness.GetByBan(maBan));

        [HttpGet("mang-di"), Quyen(M.GoiMon, H.Xem)]
        public IActionResult MangDi() => Ok(_donBusiness.GetMangDi());

        [HttpPost("mo-ban"), Quyen(M.GoiMon, H.Them)]
        public IActionResult MoBan([FromBody] MoBanModel model) => DaTao(_donBusiness.MoBan(model, MaNV));

        [HttpPost("tao-mang-di"), Quyen(M.GoiMon, H.Them)]
        public IActionResult TaoMangDi([FromBody] MangDiModel model) => DaTao(_donBusiness.TaoMangDi(model, MaNV));

        [HttpPost("da-don/{maBan:int}"), Quyen(M.GoiMon, H.Sua)]
        public IActionResult DaDon(int maBan)
        {
            _donBusiness.DaDon(maBan);
            return ThanhCong("Bàn đã sẵn sàng.");
        }

        [HttpPost("tam-tinh/{maDon:int}"), Quyen(M.GoiMon, H.Sua)]
        public IActionResult TamTinh(int maDon) => Ok(_donBusiness.TamTinh(maDon));

        [HttpPost("huy"), Quyen(M.GoiMon, H.Xoa)]
        public IActionResult Huy([FromBody] HuyDonModel model)
        {
            _donBusiness.Huy(model, MaNV);
            return ThanhCong("Đã hủy đơn.");
        }

        [HttpPost("chuyen-ban"), Quyen(M.ChuyenGopBan, H.Sua)]
        public IActionResult ChuyenBan([FromBody] ChuyenBanModel model) => Ok(_donBusiness.ChuyenBan(model, MaNV));

        [HttpPost("gop-ban"), Quyen(M.ChuyenGopBan, H.Sua)]
        public IActionResult GopBan([FromBody] GopBanModel model) => Ok(_donBusiness.GopBan(model, MaNV));

        [HttpPost("tach-ban"), Quyen(M.ChuyenGopBan, H.Sua)]
        public IActionResult TachBan([FromBody] TachBanModel model) => Ok(_donBusiness.TachBan(model, MaNV));
    }

    public class GoiMonController : ApiControllerBase
    {
        private readonly IGoiMonBLL _goiMonBusiness;
        public GoiMonController(IGoiMonBLL business) => _goiMonBusiness = business;

        [HttpPost("thuc-don"), Quyen(M.GoiMon, H.Xem)]
        public IActionResult ThucDon([FromBody] TimKiemMonModel model) => Ok(_goiMonBusiness.ThucDon(model));

        [HttpGet("chi-tiet-mon/{maMon:int}"), Quyen(M.GoiMon, H.Xem)]
        public IActionResult ChiTietMon(int maMon) => Ok(_goiMonBusiness.ChiTietMon(maMon));

        [HttpPost("them-mon"), Quyen(M.GoiMon, H.Them)]
        public IActionResult ThemMon([FromBody] ThemMonModel model) => Ok(_goiMonBusiness.ThemMon(model));

        [HttpPost("sua-mon"), Quyen(M.GoiMon, H.Sua)]
        public IActionResult SuaMon([FromBody] SuaMonModel model) => Ok(_goiMonBusiness.SuaMon(model));

        [HttpDelete("xoa-mon/{maCTDon:int}"), Quyen(M.GoiMon, H.Xoa)]
        public IActionResult XoaMon(int maCTDon) => Ok(_goiMonBusiness.XoaMon(maCTDon, MaNV));

        // Xem thành tiền để báo khách trước khi xác nhận cân
        [HttpPost("tinh-tien"), Quyen(M.GoiMon, H.Xem)]
        public IActionResult TinhTien([FromBody] CanModel model) => Ok(_goiMonBusiness.TinhTien(model));

        [HttpPost("can"), Quyen(M.GoiMon, H.Them)]
        public IActionResult Can([FromBody] CanModel model) => Ok(_goiMonBusiness.Can(model, MaNV));

        [HttpPost("gui-bep/{maDon:int}"), Quyen(M.GoiMon, H.Them)]
        public IActionResult GuiBep(int maDon) => Ok(_goiMonBusiness.GuiBep(maDon, MaNV));

        [HttpPost("huy-mon"), Quyen(M.GoiMon, H.Xoa)]
        public IActionResult HuyMon([FromBody] HuyMonModel model) => Ok(_goiMonBusiness.HuyMon(model, MaNV));

        [HttpPost("ra-mon/{maCTDon:int}"), Quyen(M.GoiMon, H.Sua)]
        public IActionResult RaMon(int maCTDon) => Ok(_goiMonBusiness.RaMon(maCTDon));
    }

    public class GiaoHangController : ApiControllerBase
    {
        private readonly IGiaoHangBLL _giaoHangBusiness;
        public GiaoHangController(IGiaoHangBLL business) => _giaoHangBusiness = business;

        [HttpPost("search"), Quyen(M.GiaoHang, H.Xem)]
        public IActionResult Search([FromBody] TimKiemGiaoHangModel model) => Ok(_giaoHangBusiness.Search(model));

        [HttpGet("get-by-id/{id:int}"), Quyen(M.GiaoHang, H.Xem)]
        public IActionResult GetById(int id) => Ok(_giaoHangBusiness.GetById(id));

        [HttpPost("create"), Quyen(M.GiaoHang, H.Them)]
        public IActionResult Create([FromBody] TaoGiaoHangModel model) => DaTao(_giaoHangBusiness.Create(model, MaNV));

        [HttpPost("gui-bep/{id:int}"), Quyen(M.GiaoHang, H.Sua)]
        public IActionResult GuiBep(int id) => Ok(_giaoHangBusiness.GuiBep(id, MaNV));

        [HttpPost("giao-shipper"), Quyen(M.GiaoHang, H.Sua)]
        public IActionResult GiaoShipper([FromBody] GiaoShipperModel model) => Ok(_giaoHangBusiness.GiaoShipper(model));

        [HttpPost("hoan-thanh/{id:int}"), Quyen(M.GiaoHang, H.Sua)]
        public IActionResult HoanThanh(int id) => Ok(_giaoHangBusiness.HoanThanh(id));

        [HttpPost("huy"), Quyen(M.GiaoHang, H.Xoa)]
        public IActionResult Huy([FromBody] HuyDonModel model) => Ok(_giaoHangBusiness.Huy(model, MaNV));
    }
}
