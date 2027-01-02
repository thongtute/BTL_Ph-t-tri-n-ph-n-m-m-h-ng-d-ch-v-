using Asp.Versioning;
using BLL.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Model;
using System.Security.Claims;

namespace BTL.Controllers
{
    [Authorize]
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    public class DangNhapController : ControllerBase
    {
        private readonly IDangNhapBLL _dangNhapBusiness;
        public DangNhapController(IDangNhapBLL dangNhapBusiness)
        {
            _dangNhapBusiness = dangNhapBusiness;
        }

        // Trang quản trị: tên đăng nhập và mật khẩu
        [AllowAnonymous]
        [EnableRateLimiting("DangNhapPolicy")]
        [Route("login")]
        [HttpPost]
        public ActionResult<KetQuaDangNhapModel> Login([FromBody] DangNhapModel model)
        {
            return _dangNhapBusiness.DangNhap(model);
        }

        // Máy POS dùng chung: chọn tên và nhập PIN
        [AllowAnonymous]
        [EnableRateLimiting("DangNhapPolicy")]
        [Route("login-pin")]
        [HttpPost]
        public ActionResult<KetQuaDangNhapModel> LoginPin([FromBody] DangNhapPinModel model)
        {
            return _dangNhapBusiness.DangNhapPin(model);
        }

        // Danh sách tên để chọn trên máy POS, gọi trước khi đăng nhập
        [AllowAnonymous]
        [Route("nhan-vien-pos")]
        [HttpGet]
        public ActionResult<List<NhanVienPosModel>> GetNhanVienPos()
        {
            return _dangNhapBusiness.GetListPos();
        }

        // Nhân viên quên mật khẩu, tự đặt lại bằng PIN cá nhân
        [AllowAnonymous]
        [EnableRateLimiting("DangNhapPolicy")]
        [Route("quen-mat-khau")]
        [HttpPost]
        public IActionResult QuenMatKhau([FromBody] QuenMatKhauModel model)
        {
            _dangNhapBusiness.QuenMatKhau(model);
            return Ok(new { message = "Đã đặt lại mật khẩu." });
        }

        // Admin cấp lại mật khẩu, PIN (cấp lại PIN cũng mở khoá PIN)
        [Authorize(Roles = "Admin")]
        [Route("cap-lai")]
        [HttpPost]
        public IActionResult CapLai([FromBody] CapLaiModel model)
        {
            var maNVThucHien = int.Parse(User.FindFirstValue("sub")!);
            _dangNhapBusiness.CapLai(model, maNVThucHien);
            return Ok(new { message = "Đã cấp lại." });
        }

        // Thông tin người đang đăng nhập, dùng để thử token
        [Route("me")]
        [HttpGet]
        public IActionResult Me()
        {
            return Ok(new
            {
                maNV = User.FindFirstValue("sub"),
                hoTen = User.FindFirstValue("name"),
                tenVaiTro = User.FindFirstValue("role")
            });
        }
    }
}
