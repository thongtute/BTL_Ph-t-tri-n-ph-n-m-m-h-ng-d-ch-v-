using Microsoft.AspNetCore.Mvc;

namespace BTL.Common
{
    // Phần chung của các controller
    [ApiController]
    [Route("api/[controller]")]
    public abstract class ApiControllerBase : ControllerBase
    {
        // Tài khoản "phucvu" trong CSDL
        private const int MaNVMacDinh = 4;

        // Chưa có đăng nhập nên lấy mã nhân viên từ header X-MaNV.
        // Khi có đăng nhập thì thay bằng mã trong token.
        protected int MaNV => int.TryParse(Request.Headers["X-MaNV"], out var ma) ? ma : MaNVMacDinh;

        protected IActionResult DaTao(object ketQua) => StatusCode(StatusCodes.Status201Created, ketQua);

        protected IActionResult ThanhCong(string thongBao) => Ok(new { message = thongBao });
    }
}
