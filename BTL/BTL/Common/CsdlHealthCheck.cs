using DAL.Helper.interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BTL.Common
{
    public class CsdlHealthCheck : IHealthCheck
    {
        private readonly Idatahelper _dbHelper;
        public CsdlHealthCheck(Idatahelper dbHelper) => _dbHelper = dbHelper;

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                _dbHelper.ExecuteScalar<int>("SELECT 1");
                return Task.FromResult(HealthCheckResult.Healthy());
            }
            catch (Exception e)
            {
                return Task.FromResult(HealthCheckResult.Unhealthy("Không kết nối được CSDL.", e));
            }
        }
    }
}
