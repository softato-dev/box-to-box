using MailMigrator.Core.Models;
using MailMigrator.Core.Common;

namespace MailMigrator.Core.Services;

/// <summary>
/// Interface for migration orchestration service.
/// </summary>
public interface IMigrationService
{
    Task<Result> StartMigrationAsync(MigrationJob job, IProgress<MigrationProgress> progress, CancellationToken cancellationToken = default);
    Task<Result> CancelMigrationAsync(string jobId, CancellationToken cancellationToken = default);
    Task<MigrationJob?> GetJobStatusAsync(string jobId, CancellationToken cancellationToken = default);
    Task<List<MigrationJob>> GetAllJobsAsync(CancellationToken cancellationToken = default);
}

public class MigrationProgress
{
    public string JobId { get; set; } = string.Empty;
    public int ItemsProcessed { get; set; }
    public int TotalItems { get; set; }
    public string CurrentItem { get; set; } = string.Empty;
    public double Percentage => TotalItems > 0 ? (double)ItemsProcessed / TotalItems * 100 : 0;
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
