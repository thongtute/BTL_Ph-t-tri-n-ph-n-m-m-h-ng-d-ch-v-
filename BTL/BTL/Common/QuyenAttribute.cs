using BLL.interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace BTL.Common
{
    // Gắn lên action cần kiểm tra quyền, ví dụ:
    // [Quyen(DanhMucQuyen.ManHinh.KhuVucBan, DanhMucQuyen.HanhDong.Them)]
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class QuyenAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _manHinh;
        private readonly string _hanhDong;

        public QuyenAttribute(string manHinh, string hanhDong)
        {
            _manHinh = manHinh;
            _hanhDong = hanhDong;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!int.TryParse(context.HttpContext.User.FindFirstValue("sub"), out var maNV))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var phanQuyen = context.HttpContext.RequestServices.GetRequiredService<IPhanQuyenBLL>();
            if (!phanQuyen.CoQuyen(maNV, _manHinh, _hanhDong))
            {
                context.Result = new ObjectResult(new ErrorResponse
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Title = "Forbidden",
                    Detail = "Bạn không có quyền thực hiện thao tác này.",
                    Instance = context.HttpContext.Request.Path.Value,
                    TraceId = context.HttpContext.TraceIdentifier
                })
                { StatusCode = StatusCodes.Status403Forbidden };
            }
        }
    }
}
