namespace MailMigrator.Core.Models;

/// <summary>
/// Represents a migration job with source and destination configuration.
/// </summary>
public class MigrationJob
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty; // IMAP, Exchange, etc.
    public string SourceHost { get; set; } = string.Empty;
    public int SourcePort { get; set; } = 993;
    public string SourceUsername { get; set; } = string.Empty;
    public string SourcePassword { get; set; } = string.Empty;
    public bool SourceUseSsl { get; set; } = true;
    public string DestinationType { get; set; } = string.Empty; // IMAP, Nextcloud, etc.
    public string DestinationHost { get; set; } = string.Empty;
    public int DestinationPort { get; set; } = 993;
    public string DestinationUsername { get; set; } = string.Empty;
    public string DestinationPassword { get; set; } = string.Empty;
    public bool DestinationUseSsl { get; set; } = true;
    public bool MigrateEmails { get; set; } = true;
    public bool MigrateCalendars { get; set; } = true;
    public bool MigrateContacts { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public MigrationStatus Status { get; set; } = MigrationStatus.Pending;
    public int ItemsProcessed { get; set; }
    public int TotalItems { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

public enum MigrationStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    Cancelled
}
