namespace Haimen_Hospital_System
{
    /// <summary>How a service is doing right now.</summary>
    public enum HealthStatus { Unknown, Checking, Healthy, Degraded, Down }

    /// <summary>The outcome of one health probe.</summary>
    public sealed class HealthCheckResult
    {
        /// <summary>Healthy for a success, Down for a failure. A HealthIndicator reclassifies successes by latency.</summary>
        public HealthStatus Status { get; }

        /// <summary>Round-trip time of the probe in milliseconds (0 for a failure).</summary>
        public int LatencyMs { get; }

        /// <summary>A short human-readable note ("OK", "Connection refused").</summary>
        public string Message { get; }

        public DateTime CheckedAt { get; }

        public HealthCheckResult(HealthStatus status, int latencyMs, string message, DateTime checkedAt)
        {
            Status = status;
            LatencyMs = Math.Max(0, latencyMs);
            Message = message ?? "";
            CheckedAt = checkedAt;
        }

        /// <summary>The probe answered after this many milliseconds.</summary>
        public static HealthCheckResult Success(int latencyMs) =>
            new(HealthStatus.Healthy, latencyMs, "OK", DateTime.Now);

        /// <summary>The probe did not get an answer.</summary>
        public static HealthCheckResult Failure(string message) =>
            new(HealthStatus.Down, 0, message, DateTime.Now);
    }

    /// <summary>
    /// The seam a real backend implements later: one named probe that can be awaited. A HealthIndicator runs
    /// whichever IHealthCheck it is given (SimulatedHealthCheck for now).
    /// </summary>
    public interface IHealthCheck
    {
        string Name { get; }
        Task<HealthCheckResult> CheckAsync(CancellationToken ct);
    }

    /// <summary>A stand-in probe that waits a random time and sometimes degrades or fails, so the UI can be shown working.</summary>
    public sealed class SimulatedHealthCheck : IHealthCheck
    {
        private readonly Random _random = new();

        public string Name { get; set; } = "Simulated service";

        /// <summary>Fastest simulated answer, in ms.</summary>
        public int MinLatencyMs { get; set; } = 30;

        /// <summary>Slowest normal simulated answer, in ms.</summary>
        public int MaxLatencyMs { get; set; } = 200;

        /// <summary>Chance (0 to 1) that a check is slow: a latency spike is added on top.</summary>
        public double DegradedChance { get; set; }

        /// <summary>Chance (0 to 1) that a check fails outright.</summary>
        public double FailureChance { get; set; }

        public SimulatedHealthCheck() { }

        public SimulatedHealthCheck(string name, int minLatencyMs, int maxLatencyMs, double degradedChance = 0, double failureChance = 0)
        {
            Name = name;
            MinLatencyMs = minLatencyMs;
            MaxLatencyMs = maxLatencyMs;
            DegradedChance = degradedChance;
            FailureChance = failureChance;
        }

        public async Task<HealthCheckResult> CheckAsync(CancellationToken ct)
        {
            int lo = Math.Min(MinLatencyMs, MaxLatencyMs), hi = Math.Max(MinLatencyMs, MaxLatencyMs);
            int latency = _random.Next(lo, hi + 1);
            bool slow = _random.NextDouble() < DegradedChance;
            bool fail = _random.NextDouble() < FailureChance;
            if (slow) latency += _random.Next(250, 700);

            await Task.Delay(latency, ct);

            return fail
                ? HealthCheckResult.Failure("Simulated failure: " + Name + " did not respond")
                : HealthCheckResult.Success(latency);
        }
    }

    public sealed class HealthStatusChangedEventArgs : EventArgs
    {
        public HealthStatus OldStatus { get; }
        public HealthStatus NewStatus { get; }

        public HealthStatusChangedEventArgs(HealthStatus oldStatus, HealthStatus newStatus)
        {
            OldStatus = oldStatus;
            NewStatus = newStatus;
        }
    }
}
