namespace MailMigrator.Core.Models;

/// <summary>
/// Represents a calendar event for migration operations.
/// </summary>
public class CalendarEvent
{
    public string Uid { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Organizer { get; set; } = string.Empty;
    public string[] Attendees { get; set; } = Array.Empty<string>();
    public byte[] RawIcalData { get; set; } = Array.Empty<byte>();
    public bool IsEncrypted { get; set; }
}
