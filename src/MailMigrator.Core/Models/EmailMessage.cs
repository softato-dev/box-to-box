namespace MailMigrator.Core.Models;

/// <summary>
/// Represents an email message with metadata for migration operations.
/// </summary>
public class EmailMessage
{
    public string MessageId { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string[] To { get; set; } = Array.Empty<string>();
    public string[] Cc { get; set; } = Array.Empty<string>();
    public string[] Bcc { get; set; } = Array.Empty<string>();
    public DateTime Date { get; set; }
    public string BodyText { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
    public byte[] RawData { get; set; } = Array.Empty<byte>();
    public bool IsEncrypted { get; set; }
    public string[] AttachmentIds { get; set; } = Array.Empty<string>();
}
