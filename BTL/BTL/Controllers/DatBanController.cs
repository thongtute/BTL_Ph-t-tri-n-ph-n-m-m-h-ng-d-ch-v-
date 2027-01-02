using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;
using M = BLL.Common.DanhMucQuyen.ManHinh;
using H = BLL.Common.DanhMucQuyen.HanhDong;

namespace BTL.Controllers
{
    public class DatBanController : ApiControllerBase
    {
        private readonly IDatBanBLL _datBanBusiness;
        public DatBanController(IDatBanBLL business) => _datBanBusiness = business;

        [HttpPost("search"), Quyen(M.DatBan, H.Xem)]
        public IActionResult Search([FromBody] TimKiemDatBanModel model) => Ok(_datBanBusiness.Search(model));

        [HttpGet("get-by-id/{id:int}"), Quyen(M.DatBan, H.Xem)]
        public IActionResult GetById(int id) => Ok(_datBanBusiness.GetById(id));

        [HttpGet("goi-y-ban"), Quyen(M.DatBan, H.Xem)]
        public IActionResult GoiYBan([FromQuery] DateTime thoiGianDen, [FromQuery] int soKhach) =>
            Ok(_datBanBusiness.GoiYBan(thoiGianDen, soKhach));

        [HttpPost("create"), Quyen(M.DatBan, H.Them)]
        public IActionResult Create([FromBody] PhieuDatBanModel model) => DaTao(_datBanBusiness.Create(model, MaNV));

        [HttpPost("update"), Quyen(M.DatBan, H.Sua)]
        public IActionResult Update([FromBody] PhieuDatBanModel model) => Ok(_datBanBusiness.Update(model));

        [HttpPost("huy"), Quyen(M.DatBan, H.Xoa)]
        public IActionResult Huy([FromBody] HuyDatBanModel model)
        {
            _datBanBusiness.Huy(model, MaNV);
            return ThanhCong("Đã hủy đặt bàn.");
        }

        [HttpPost("check-in"), Quyen(M.DatBan, H.Sua)]
        public IActionResult CheckIn([FromBody] CheckInModel model) => Ok(_datBanBusiness.CheckIn(model, MaNV));
    }
}
