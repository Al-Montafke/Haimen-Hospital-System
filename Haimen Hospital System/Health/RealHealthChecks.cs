using HaimenHospital.Core.Data;
using HaimenHospital.Core.Services;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace Haimen_Hospital_System
{
    /// <summary>
    /// A real probe: runs a small piece of the app's own work off the UI thread and times it.
    /// Any exception means the service is down, and its message is shown on the card.
    /// </summary>
    public sealed class RealHealthCheck : IHealthCheck
    {
        private readonly Action _probe;

        public string Name { get; }

        public RealHealthCheck(string name, Action probe)
        {
            Name = name;
            _probe = probe;
        }

        public async Task<HealthCheckResult> CheckAsync(CancellationToken ct)
        {
            var timer = Stopwatch.StartNew();
            try
            {
                await Task.Run(_probe, ct);
                return HealthCheckResult.Success((int)timer.ElapsedMilliseconds);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { return HealthCheckResult.Failure(ex.Message); }
        }

        // The four services on the System Health page, each checked the way the app really uses it
        public static RealHealthCheck Database() => new("Database", () =>
        {
            using var connection = Db.Open();
            using var command = new SqlCommand("SELECT COUNT(*) FROM Users", connection);
            command.ExecuteScalar();
        });

        public static RealHealthCheck Registry() => new("National Registry Lookup", () =>
            new JsonNationalRegistry().Find("health-check"));   // reads and parses the whole file; no match is fine

        public static RealHealthCheck Hashing() => new("Password Hashing Service", () =>
        {
            var stored = PasswordHasher.Hash("health-check");
            if (!PasswordHasher.Verify("health-check", stored))
                throw new InvalidOperationException("A hashed password didn't verify");
        });

        public static RealHealthCheck Storage() => new("Storage", () =>
        {
            using var connection = Db.Open();
            using var command = new SqlCommand("SELECT COUNT(*) FROM Attachments", connection);
            command.ExecuteScalar();
            var temp = Path.Combine(Path.GetTempPath(), "Haimen Hospital");   // where opened attachments are written
            Directory.CreateDirectory(temp);
        });
    }
}
