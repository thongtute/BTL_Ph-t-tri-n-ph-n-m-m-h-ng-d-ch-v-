using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BTL.Common
{
    // Phần chung của các controller cần đăng nhập
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected int MaNV => int.Parse(User.FindFirstValue("sub")!);

        protected IActionResult DaTao(object ketQua) => StatusCode(StatusCodes.Status201Created, ketQua);

        protected IActionResult ThanhCong(string thongBao) => Ok(new { message = thongBao });
    }
}
