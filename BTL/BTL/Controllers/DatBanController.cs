using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BTL.Controllers
{
    public class DatBanController : ApiControllerBase
    {
        private readonly IDatBanBLL _datBanBusiness;
        public DatBanController(IDatBanBLL business) => _datBanBusiness = business;

        [HttpPost("search")]
        public IActionResult Search([FromBody] TimKiemDatBanModel model) => Ok(_datBanBusiness.Search(model));

        [HttpGet("get-by-id/{id:int}")]
        public IActionResult GetById(int id) => Ok(_datBanBusiness.GetById(id));

        [HttpGet("goi-y-ban")]
        public IActionResult GoiYBan([FromQuery] DateTime thoiGianDen, [FromQuery] int soKhach) =>
            Ok(_datBanBusiness.GoiYBan(thoiGianDen, soKhach));

        [HttpPost("create")]
        public IActionResult Create([FromBody] PhieuDatBanModel model) => DaTao(_datBanBusiness.Create(model, MaNV));

        [HttpPost("update")]
        public IActionResult Update([FromBody] PhieuDatBanModel model) => Ok(_datBanBusiness.Update(model));

        [HttpPost("huy")]
        public IActionResult Huy([FromBody] HuyDatBanModel model)
        {
            _datBanBusiness.Huy(model, MaNV);
            return ThanhCong("Đã hủy đặt bàn.");
        }

        [HttpPost("check-in")]
        public IActionResult CheckIn([FromBody] CheckInModel model) => Ok(_datBanBusiness.CheckIn(model, MaNV));
    }
}
