using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace BTL.Controllers
{
    public class BepController : ApiControllerBase
    {
        private readonly IBepBLL _bepBusiness;
        public BepController(IBepBLL business) => _bepBusiness = business;

        [HttpGet("get-list")]
        public IActionResult GetList([FromQuery] bool lichSu = false) => Ok(_bepBusiness.GetList(lichSu));

        [HttpPost("doi-trang-thai")]
        public IActionResult DoiTrangThai([FromBody] TrangThaiMonModel model)
        {
            _bepBusiness.DoiTrangThai(model);
            return ThanhCong("Đã cập nhật trạng thái món.");
        }

        [HttpPost("da-xem-huy/{maCTDon:int}")]
        public IActionResult DaXemHuy(int maCTDon)
        {
            _bepBusiness.DaXemHuy(maCTDon);
            return ThanhCong("Đã xem.");
        }

        [HttpPost("bao-het")]
        public IActionResult BaoHet([FromBody] BaoHetModel model)
        {
            _bepBusiness.BaoHet(model);
            return ThanhCong(model.Het ? "Đã báo hết món." : "Đã mở bán lại.");
        }
    }
}
