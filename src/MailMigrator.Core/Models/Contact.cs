namespace MailMigrator.Core.Models;

/// <summary>
/// Represents a contact for migration operations.
/// </summary>
public class Contact
{
    public string Uid { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public byte[] RawVcardData { get; set; } = Array.Empty<byte>();
    public bool IsEncrypted { get; set; }
}
