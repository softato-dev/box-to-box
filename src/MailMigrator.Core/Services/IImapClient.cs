using MailMigrator.Core.Models;
using MailMigrator.Core.Common;

namespace MailMigrator.Core.Services;

/// <summary>
/// Interface for IMAP client operations.
/// </summary>
public interface IImapClient
{
    Task<Result> ConnectAsync(string host, int port, bool useSsl, string username, string password, CancellationToken cancellationToken = default);
    Task<Result> DisconnectAsync(CancellationToken cancellationToken = default);
    Task<Result<List<string>>> ListFoldersAsync(CancellationToken cancellationToken = default);
    Task<Result<List<EmailMessage>>> GetMessagesAsync(string folder, CancellationToken cancellationToken = default);
    Task<Result<EmailMessage>> GetMessageAsync(string messageId, CancellationToken cancellationToken = default);
    Task<Result> UploadMessageAsync(string destinationFolder, EmailMessage message, CancellationToken cancellationToken = default);
    Task<Result> DeleteMessageAsync(string messageId, CancellationToken cancellationToken = default);
}
