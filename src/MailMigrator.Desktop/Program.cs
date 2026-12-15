using MailMigrator.Core.Models;
using MailMigrator.Core.Services;
using Microsoft.Extensions.Logging;

namespace MailMigrator.Desktop;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== MailMigrator - Email & Calendar Migration Tool ===");
        Console.WriteLine();

        // Create services
        var encryptionService = new EncryptionService();
        var sourceClient = new ImapClient(new MockLogger<ImapClient>());
        var destinationClient = new ImapClient(new MockLogger<ImapClient>());
        var migrationService = new MigrationService(sourceClient, destinationClient, encryptionService, new MockLogger<MigrationService>());

        // Create a sample migration job
        var job = new MigrationJob
        {
            Name = "Test Migration",
            SourceHost = "imap.example.com",
            SourcePort = 993,
            SourceUsername = "user@example.com",
            SourcePassword = "password",
            SourceUseSsl = true,
            DestinationHost = "imap.destination.com",
            DestinationPort = 993,
            DestinationUsername = "user@destination.com",
            DestinationPassword = "password",
            DestinationUseSsl = true,
            MigrateEmails = true,
            MigrateCalendars = true,
            MigrateContacts = true
        };

        Console.WriteLine($"Starting migration: {job.Name}");
        Console.WriteLine($"Source: {job.SourceHost}:{job.SourcePort}");
        Console.WriteLine($"Destination: {job.DestinationHost}:{job.DestinationPort}");
        Console.WriteLine();

        var progress = new Progress<MigrationProgress>(p =>
        {
            Console.WriteLine($"Progress: {p.Percentage:F1}% - {p.CurrentItem} ({p.ItemsProcessed}/{p.TotalItems})");
        });

        var result = await migrationService.StartMigrationAsync(job, progress, CancellationToken.None);

        if (result.IsSuccess)
        {
            Console.WriteLine("\nMigration completed successfully!");
        }
        else
        {
            Console.WriteLine($"\nMigration failed: {result.Error}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}

// Simple mock logger for demonstration
class MockLogger<T> : ILogger<T>
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null!;
    public bool IsEnabled(LogLevel logLevel) => false;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        Console.WriteLine($"[{logLevel}] {formatter(state, exception)}");
    }
}
