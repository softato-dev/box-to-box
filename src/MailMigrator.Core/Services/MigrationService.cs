using MailMigrator.Core.Models;
using MailMigrator.Core.Common;
using Microsoft.Extensions.Logging;

namespace MailMigrator.Core.Services;

/// <summary>
/// Orchestrates migration operations between email providers.
/// </summary>
public class MigrationService : IMigrationService
{
    private readonly IImapClient _sourceClient;
    private readonly IImapClient _destinationClient;
    private readonly IEncryptionService _encryptionService;
    private readonly ILogger<MigrationService> _logger;
    private readonly Dictionary<string, MigrationJob> _jobs = new();
    private readonly Dictionary<string, CancellationTokenSource> _ctsMap = new();
    private bool _disposed;

    public MigrationService(IImapClient sourceClient, IImapClient destinationClient, IEncryptionService encryptionService, ILogger<MigrationService> logger)
    {
        _sourceClient = sourceClient;
        _destinationClient = destinationClient;
        _encryptionService = encryptionService;
        _logger = logger;
    }

    public async Task<Result> StartMigrationAsync(MigrationJob job, IProgress<MigrationProgress> progress, CancellationToken cancellationToken = default)
    {
        try
        {
            job.Status = MigrationStatus.Running;
            _jobs[job.Id] = job;

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _ctsMap[job.Id] = cts;

            // Connect to source
            var connectResult = await _sourceClient.ConnectAsync(
                job.SourceHost, job.SourcePort, job.SourceUseSsl,
                job.SourceUsername, job.SourcePassword, cts.Token);
            if (!connectResult.IsSuccess)
            {
                job.Status = MigrationStatus.Failed;
                job.ErrorMessage = connectResult.Error;
                return connectResult;
            }

            // Connect to destination
            var destConnectResult = await _destinationClient.ConnectAsync(
                job.DestinationHost, job.DestinationPort, job.DestinationUseSsl,
                job.DestinationUsername, job.DestinationPassword, cts.Token);
            if (!destConnectResult.IsSuccess)
            {
                job.Status = MigrationStatus.Failed;
                job.ErrorMessage = destConnectResult.Error;
                await _sourceClient.DisconnectAsync(cts.Token);
                return destConnectResult;
            }

            // List folders
            var foldersResult = await _sourceClient.ListFoldersAsync(cts.Token);
            if (!foldersResult.IsSuccess)
            {
                job.Status = MigrationStatus.Failed;
                job.ErrorMessage = foldersResult.Error;
                await DisconnectClients(cts.Token);
                return Result.Failure(foldersResult.Error);
            }

            var folders = foldersResult.Value;
            job.TotalItems = folders.Count;
            int processed = 0;

            foreach (var folder in folders)
            {
                if (cts.Token.IsCancellationRequested)
                {
                    job.Status = MigrationStatus.Cancelled;
                    break;
                }

                var messagesResult = await _sourceClient.GetMessagesAsync(folder, cts.Token);
                if (!messagesResult.IsSuccess)
                {
                    continue; // Skip failed folders
                }

                foreach (var message in messagesResult.Value)
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        job.Status = MigrationStatus.Cancelled;
                        break;
                    }

                    // Encrypt sensitive data
                    var key = _encryptionService.GenerateKey();
                    var rawData = message.RawData;
                    var encryptedData = await _encryptionService.EncryptAsync(rawData, key, cts.Token);
                    message.RawData = encryptedData;
                    message.IsEncrypted = true;

                    var uploadResult = await _destinationClient.UploadMessageAsync(folder, message, cts.Token);
                    if (!uploadResult.IsSuccess)
                    {
                        _logger.LogWarning("Failed to upload message {MessageId} to {Folder}", message.MessageId, folder);
                    }

                    processed++;
                    job.ItemsProcessed = processed;

                    progress.Report(new MigrationProgress
                    {
                        JobId = job.Id,
                        ItemsProcessed = processed,
                        TotalItems = job.TotalItems,
                        CurrentItem = message.Subject,
                        Status = "Migrating",
                        Timestamp = DateTime.UtcNow
                    });
                }
            }

            job.Status = MigrationStatus.Completed;
            await DisconnectClients(cts.Token);

            return Result.Success();
        }
        catch (Exception ex)
        {
            job.Status = MigrationStatus.Failed;
            job.ErrorMessage = ex.Message;
            return Result.Failure($"Migration failed: {ex.Message}");
        }
        finally
        {
            if (_ctsMap.ContainsKey(job.Id))
            {
                _ctsMap[job.Id].Dispose();
                _ctsMap.Remove(job.Id);
            }
        }
    }

    public async Task<Result> CancelMigrationAsync(string jobId, CancellationToken cancellationToken = default)
    {
        if (_ctsMap.TryGetValue(jobId, out var cts))
        {
            cts.Cancel();
            return Result.Success();
        }
        return Result.Failure($"Job {jobId} not found");
    }

    public Task<MigrationJob?> GetJobStatusAsync(string jobId, CancellationToken cancellationToken = default)
    {
        _jobs.TryGetValue(jobId, out var job);
        return Task.FromResult(job);
    }

    public Task<List<MigrationJob>> GetAllJobsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_jobs.Values.ToList());
    }

    private async Task DisconnectClients(CancellationToken cancellationToken)
    {
        await _sourceClient.DisconnectAsync(cancellationToken);
        await _destinationClient.DisconnectAsync(cancellationToken);
    }
}
