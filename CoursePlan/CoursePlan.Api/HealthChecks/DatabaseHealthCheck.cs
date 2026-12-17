using CoursePlan.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CoursePlan.Api.HealthChecks;

public class DatabaseHealthCheck : IHealthCheck
{
    private readonly CoursePlanDbContext _context;
    private readonly ILogger<DatabaseHealthCheck> _logger;

    public DatabaseHealthCheck(
        CoursePlanDbContext context,
        ILogger<DatabaseHealthCheck> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await _context.Database
                .CanConnectAsync(cancellationToken);

            if (canConnect)
            {
                return HealthCheckResult.Healthy(
                    "Database connection is available.");
            }

            _logger.LogWarning(
                "Database health check failed.");

            return HealthCheckResult.Unhealthy(
                "Database connection is unavailable.");
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(
                "Database health check failed with {ExceptionType}.",
                exception.GetType().Name);

            return HealthCheckResult.Unhealthy(
                "Database connection is unavailable.");
        }
    }
}