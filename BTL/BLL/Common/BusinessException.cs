namespace BLL.Common
{
    // Lỗi nghiệp vụ kèm mã HTTP, middleware ở tầng API đổi thành JSON
    public class BusinessException : Exception
    {
        public int StatusCode { get; }

        public BusinessException(string message, int statusCode = 400) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
