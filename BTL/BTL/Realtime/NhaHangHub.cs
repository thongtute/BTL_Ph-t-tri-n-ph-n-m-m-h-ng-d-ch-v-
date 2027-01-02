using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BTL.Realtime
{
    // Thiết bị chỉ nhận sự kiện, mọi thao tác vẫn đi qua API
    [Authorize]
    public class NhaHangHub : Hub
    {
    }

    public class SubUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection) => connection.User?.FindFirst("sub")?.Value;
    }
}
