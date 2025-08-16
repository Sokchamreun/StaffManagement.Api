using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;
using StaffManagement.Domain.Constants;

namespace StaffManagement.Infrastructure;

public interface IApplicationDbHealthCheck : IHealthCheck
{
}

public class ApplicationDbHealthCheck : IApplicationDbHealthCheck
{
    private readonly string connectionString;
    private readonly int threshold;

    public ApplicationDbHealthCheck(IConfiguration configuration, int threshold = 100)
    {
        connectionString = configuration.GetConnectionString(ConnectionStringConstant.SECURITY);
        this.threshold = threshold;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            // Check if can query
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT count(*) FROM pg_stat_activity";
            //cmd.CommandText = "SELECT 1;";
            var connections = (long)(await cmd.ExecuteScalarAsync(cancellationToken))!;

            var status = connections < threshold ? HealthStatus.Healthy : HealthStatus.Degraded;

            return new HealthCheckResult(
                status,
                description: $"Database check with {connections} active connections",
                data: new Dictionary<string, object>
                {
                    { "connections", connections },
                    { "threshold", threshold }
                });
        }
        catch (Exception ex)
        {
            return new HealthCheckResult(
                HealthStatus.Unhealthy,
                description: "Failed to connect to database",
                exception: ex);
        }
    }
}
