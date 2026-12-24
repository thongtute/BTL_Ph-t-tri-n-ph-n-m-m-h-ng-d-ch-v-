using Microsoft.AspNetCore.Mvc;

namespace BTL.Common
{
    // Phần chung của các controller
    [ApiController]
    [Route("api/[controller]")]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult DaTao(object ketQua) => StatusCode(StatusCodes.Status201Created, ketQua);

        protected IActionResult ThanhCong(string thongBao) => Ok(new { message = thongBao });
    }
}
