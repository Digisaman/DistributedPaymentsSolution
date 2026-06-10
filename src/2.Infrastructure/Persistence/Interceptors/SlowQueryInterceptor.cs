using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Interceptors
{
    public class SlowQueryInterceptor : DbCommandInterceptor
    {
        private readonly ILogger<SlowQueryInterceptor> _logger;
        private const long PerformanceThresholdMs = 200;

        public SlowQueryInterceptor(ILogger<SlowQueryInterceptor> logger)
        {
            _logger = logger;
        }

        public override DbDataReader ReaderExecuted(
            DbCommand command,
            CommandExecutedEventData eventData,
            DbDataReader result)
        {
            if (eventData.Duration.TotalMilliseconds > PerformanceThresholdMs)
            {
                _logger.LogWarning("[PERFORMANCE WARNING] Query execution breached threshold ({Duration}ms): {Sql}",
                    eventData.Duration.TotalMilliseconds, command.CommandText);
            }
            return base.ReaderExecuted(command, eventData, result);
        }
    }
}