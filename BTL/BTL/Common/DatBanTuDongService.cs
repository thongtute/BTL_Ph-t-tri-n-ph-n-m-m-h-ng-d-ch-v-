using BLL.interfaces;

namespace BTL.Common
{
    // Mỗi phút: đánh dấu no-show và chuyển bàn sang Đã đặt khi gần giờ
    public class DatBanTuDongService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopes;
        private readonly ILogger<DatBanTuDongService> _logger;
        public DatBanTuDongService(IServiceScopeFactory scopes, ILogger<DatBanTuDongService> logger)
        {
            _scopes = scopes;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
            try
            {
                do
                {
                    try
                    {
                        using var scope = _scopes.CreateScope();
                        scope.ServiceProvider.GetRequiredService<IDatBanBLL>().XuLyTuDong();
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, "Lỗi xử lý đặt bàn tự động.");
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}
