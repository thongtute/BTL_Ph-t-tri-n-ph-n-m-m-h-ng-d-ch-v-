using BLL.interfaces;
using Microsoft.AspNetCore.SignalR;
using System.Transactions;

namespace BTL.Realtime
{
    public class SignalRRealtime : IRealtime
    {
        private readonly IHubContext<NhaHangHub> _hub;
        private readonly ILogger<SignalRRealtime> _logger;
        public SignalRRealtime(IHubContext<NhaHangHub> hub, ILogger<SignalRRealtime> logger)
        {
            _hub = hub;
            _logger = logger;
        }

        public void GuiTatCa(string suKien, object? duLieu = null) =>
            SauKhiLuu(() => _hub.Clients.All.SendAsync(suKien, duLieu));

        public void GuiNhanVien(IEnumerable<int> maNV, string suKien, object? duLieu = null)
        {
            var ds = maNV.Select(m => m.ToString()).ToList();
            SauKhiLuu(() => _hub.Clients.Users(ds).SendAsync(suKien, duLieu));
        }

        // Đang trong giao dịch thì đợi lưu xong mới gửi, để thiết bị tải lại thấy dữ liệu mới
        private void SauKhiLuu(Func<Task> gui)
        {
            var giaoDich = Transaction.Current;
            if (giaoDich == null)
                Gui(gui);
            else
                giaoDich.TransactionCompleted += (_, e) =>
                {
                    if (e.Transaction?.TransactionInformation.Status == TransactionStatus.Committed) Gui(gui);
                };
        }

        // Gửi lỗi không được làm hỏng nghiệp vụ đã lưu
        private void Gui(Func<Task> gui) =>
            _ = gui().ContinueWith(t => _logger.LogWarning(t.Exception, "Gửi realtime thất bại."), TaskContinuationOptions.OnlyOnFaulted);
    }
}
