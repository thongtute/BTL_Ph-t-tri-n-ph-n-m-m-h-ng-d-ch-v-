using Microsoft.AspNetCore.SignalR;

namespace BTL.Realtime
{
    // Thiết bị chỉ nhận sự kiện, mọi thao tác vẫn đi qua API
    public class NhaHangHub : Hub
    {
    }

    // Chưa có đăng nhập nên thiết bị tự khai mã nhân viên: /hubs/nhahang?maNV=4
    public class MaNVUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection) =>
            connection.GetHttpContext()?.Request.Query["maNV"];
    }
}
