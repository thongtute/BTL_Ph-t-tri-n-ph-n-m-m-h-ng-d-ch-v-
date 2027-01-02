using BLL.Common;
using BLL.interfaces;
using BTL.Common;
using Microsoft.AspNetCore.Mvc;
using Model;
using M = BLL.Common.DanhMucQuyen.ManHinh;
using H = BLL.Common.DanhMucQuyen.HanhDong;

namespace BTL.Controllers
{
    public class ThongBaoController : ApiControllerBase
    {
        private readonly IThongBaoBLL _thongBaoBusiness;
        public ThongBaoController(IThongBaoBLL business) => _thongBaoBusiness = business;

        // Thông báo của chính người đang đăng nhập
        [HttpGet("get-list")]
        public IActionResult GetList([FromQuery] bool chuaDoc = false) => Ok(_thongBaoBusiness.GetList(MaNV, chuaDoc));

        // Bỏ trống maTB để đánh dấu đã đọc tất cả
        [HttpPost("da-doc")]
        public IActionResult DaDoc([FromQuery] int? maTB)
        {
            _thongBaoBusiness.DaDoc(MaNV, maTB);
            return ThanhCong("Đã đánh dấu đã đọc.");
        }
    }
}
