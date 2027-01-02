using BLL.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;
using System.Security.Claims;

namespace BTL.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PhanQuyenController : ControllerBase
    {
        private readonly IPhanQuyenBLL _phanQuyenBusiness;
        public PhanQuyenController(IPhanQuyenBLL phanQuyenBusiness)
        {
            _phanQuyenBusiness = phanQuyenBusiness;
        }

        // Danh sách màn hình và hành động cố định, để vẽ bảng tick quyền
        [Authorize(Roles = "Admin")]
        [Route("danh-muc")]
        [HttpGet]
        public IActionResult GetDanhMuc()
        {
            return Ok(_phanQuyenBusiness.GetDanhMuc());
        }

        [Authorize(Roles = "Admin")]
        [Route("vai-tro")]
        [HttpGet]
        public ActionResult<List<VaiTroModel>> GetListVaiTro()
        {
            return _phanQuyenBusiness.GetListVaiTro();
        }

        [Authorize(Roles = "Admin")]
        [Route("get-by-vai-tro/{maVaiTro:int}")]
        [HttpGet]
        public ActionResult<List<QuyenModel>> GetByVaiTro(int maVaiTro)
        {
            return _phanQuyenBusiness.GetByVaiTro(maVaiTro);
        }

        [Authorize(Roles = "Admin")]
        [Route("update")]
        [HttpPost]
        public IActionResult Update([FromBody] CapNhatQuyenModel model)
        {
            _phanQuyenBusiness.Update(model, MaNV());
            return Ok(new { message = "Đã lưu quyền." });
        }

        // Quyền của người đang đăng nhập, để giao diện ẩn hiện menu
        [Route("cua-toi")]
        [HttpGet]
        public ActionResult<List<QuyenModel>> GetCuaToi()
        {
            return _phanQuyenBusiness.GetCuaNhanVien(MaNV());
        }

        private int MaNV() => int.Parse(User.FindFirstValue("sub")!);
    }
}
