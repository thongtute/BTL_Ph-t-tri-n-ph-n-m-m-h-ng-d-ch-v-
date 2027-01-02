using BLL.Common;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.WebUtilities;

namespace BTL.Common
{
    public sealed class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception) when (!context.Response.HasStarted)
            {
                var statusCode = StatusCodes.Status500InternalServerError;
                var detail = "Đã có lỗi xảy ra phía máy chủ. Vui lòng thử lại sau.";

                if (exception is SqlException { Number: 2627 or 2601 })
                {
                    statusCode = StatusCodes.Status409Conflict;
                    detail = "Dữ liệu bị trùng (tên hoặc mã đã tồn tại).";
                }
                else if (exception is SqlException { Number: 547 })
                {
                    statusCode = StatusCodes.Status409Conflict;
                    detail = "Dữ liệu đang được sử dụng ở nơi khác hoặc không hợp lệ.";
                }
                else if (exception is System.Data.SqlTypes.SqlTypeException)
                {
                    // Ví dụ ngày trước năm 1753, SQL Server không lưu được
                    statusCode = StatusCodes.Status400BadRequest;
                    detail = "Ngày giờ hoặc số nằm ngoài khoảng cho phép.";
                }
                else if (exception is BusinessException businessException)
                {
                    statusCode = businessException.StatusCode;
                    detail = businessException.Message;
                }
                else
                {
                    _logger.LogError(exception, "Lỗi chưa xử lý tại {Method} {Path}",
                        context.Request.Method, context.Request.Path);
                }

                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                await context.Response.WriteAsJsonAsync(new ErrorResponse
                {
                    StatusCode = statusCode,
                    Title = ReasonPhrases.GetReasonPhrase(statusCode),
                    Detail = detail,
                    Instance = context.Request.Path.Value,
                    TraceId = context.TraceIdentifier
                });
            }
        }
    }
}
