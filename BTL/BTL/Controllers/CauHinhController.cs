using BLL.Common;
using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;
using M = BLL.Common.DanhMucQuyen.ManHinh;
using H = BLL.Common.DanhMucQuyen.HanhDong;

namespace BTL.Controllers
{
    public class CauHinhController : ApiControllerBase
    {
        private readonly ICauHinhBLL _cauHinhBusiness;
        public CauHinhController(ICauHinhBLL business) => _cauHinhBusiness = business;

        // Ai đã đăng nhập cũng đọc được (cần để in bill, tính phí)
        [HttpGet("get")]
        public IActionResult Get() => Ok(_cauHinhBusiness.Get());

        [HttpPost("update"), Quyen(M.CauHinh, H.Sua)]
        public IActionResult Update([FromBody] CauHinhModel model) => Ok(_cauHinhBusiness.Update(model));
    }
}
