using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BTL.Controllers
{
    public class DonController : ApiControllerBase
    {
        private readonly IDonBLL _donBusiness;
        public DonController(IDonBLL business) => _donBusiness = business;

        [HttpGet("so-do")]
        public IActionResult SoDo([FromQuery] int? maKV) => Ok(_donBusiness.GetSoDo(maKV));

        [HttpGet("get-by-id/{id:int}")]
        public IActionResult GetById(int id) => Ok(_donBusiness.GetById(id));

        [HttpGet("get-by-ban/{maBan:int}")]
        public IActionResult GetByBan(int maBan) => Ok(_donBusiness.GetByBan(maBan));

        [HttpGet("mang-di")]
        public IActionResult MangDi() => Ok(_donBusiness.GetMangDi());

        [HttpPost("mo-ban")]
        public IActionResult MoBan([FromBody] MoBanModel model) => DaTao(_donBusiness.MoBan(model, MaNV));

        [HttpPost("tao-mang-di")]
        public IActionResult TaoMangDi([FromBody] MangDiModel model) => DaTao(_donBusiness.TaoMangDi(model, MaNV));

        [HttpPost("da-don/{maBan:int}")]
        public IActionResult DaDon(int maBan)
        {
            _donBusiness.DaDon(maBan);
            return ThanhCong("Bàn đã sẵn sàng.");
        }

        [HttpPost("tam-tinh/{maDon:int}")]
        public IActionResult TamTinh(int maDon) => Ok(_donBusiness.TamTinh(maDon));

        [HttpPost("huy")]
        public IActionResult Huy([FromBody] HuyDonModel model)
        {
            _donBusiness.Huy(model, MaNV);
            return ThanhCong("Đã hủy đơn.");
        }

        [HttpPost("chuyen-ban")]
        public IActionResult ChuyenBan([FromBody] ChuyenBanModel model) => Ok(_donBusiness.ChuyenBan(model, MaNV));

        [HttpPost("gop-ban")]
        public IActionResult GopBan([FromBody] GopBanModel model) => Ok(_donBusiness.GopBan(model, MaNV));

        [HttpPost("tach-ban")]
        public IActionResult TachBan([FromBody] TachBanModel model) => Ok(_donBusiness.TachBan(model, MaNV));
    }

    public class GoiMonController : ApiControllerBase
    {
        private readonly IGoiMonBLL _goiMonBusiness;
        public GoiMonController(IGoiMonBLL business) => _goiMonBusiness = business;

        [HttpPost("thuc-don")]
        public IActionResult ThucDon([FromBody] TimKiemMonModel model) => Ok(_goiMonBusiness.ThucDon(model));

        [HttpGet("chi-tiet-mon/{maMon:int}")]
        public IActionResult ChiTietMon(int maMon) => Ok(_goiMonBusiness.ChiTietMon(maMon));

        [HttpPost("them-mon")]
        public IActionResult ThemMon([FromBody] ThemMonModel model) => Ok(_goiMonBusiness.ThemMon(model));

        [HttpPost("sua-mon")]
        public IActionResult SuaMon([FromBody] SuaMonModel model) => Ok(_goiMonBusiness.SuaMon(model));

        [HttpDelete("xoa-mon/{maCTDon:int}")]
        public IActionResult XoaMon(int maCTDon) => Ok(_goiMonBusiness.XoaMon(maCTDon, MaNV));

        // Xem thành tiền để báo khách trước khi xác nhận cân
        [HttpPost("tinh-tien")]
        public IActionResult TinhTien([FromBody] CanModel model) => Ok(_goiMonBusiness.TinhTien(model));

        [HttpPost("can")]
        public IActionResult Can([FromBody] CanModel model) => Ok(_goiMonBusiness.Can(model, MaNV));

        [HttpPost("gui-bep/{maDon:int}")]
        public IActionResult GuiBep(int maDon) => Ok(_goiMonBusiness.GuiBep(maDon, MaNV));

        [HttpPost("huy-mon")]
        public IActionResult HuyMon([FromBody] HuyMonModel model) => Ok(_goiMonBusiness.HuyMon(model, MaNV));

        [HttpPost("ra-mon/{maCTDon:int}")]
        public IActionResult RaMon(int maCTDon) => Ok(_goiMonBusiness.RaMon(maCTDon));
    }

    public class GiaoHangController : ApiControllerBase
    {
        private readonly IGiaoHangBLL _giaoHangBusiness;
        public GiaoHangController(IGiaoHangBLL business) => _giaoHangBusiness = business;

        [HttpPost("search")]
        public IActionResult Search([FromBody] TimKiemGiaoHangModel model) => Ok(_giaoHangBusiness.Search(model));

        [HttpGet("get-by-id/{id:int}")]
        public IActionResult GetById(int id) => Ok(_giaoHangBusiness.GetById(id));

        [HttpPost("create")]
        public IActionResult Create([FromBody] TaoGiaoHangModel model) => DaTao(_giaoHangBusiness.Create(model, MaNV));

        [HttpPost("gui-bep/{id:int}")]
        public IActionResult GuiBep(int id) => Ok(_giaoHangBusiness.GuiBep(id, MaNV));

        [HttpPost("giao-shipper")]
        public IActionResult GiaoShipper([FromBody] GiaoShipperModel model) => Ok(_giaoHangBusiness.GiaoShipper(model));

        [HttpPost("hoan-thanh/{id:int}")]
        public IActionResult HoanThanh(int id) => Ok(_giaoHangBusiness.HoanThanh(id));

        [HttpPost("huy")]
        public IActionResult Huy([FromBody] HuyDonModel model) => Ok(_giaoHangBusiness.Huy(model, MaNV));
    }
}
