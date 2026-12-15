namespace MailMigrator.Core.Services;

/// <summary>
/// Interface for encryption service to encrypt/decrypt email data locally.
/// </summary>
public interface IEncryptionService
{
    Task<byte[]> EncryptAsync(byte[] data, string key, CancellationToken cancellationToken = default);
    Task<byte[]> DecryptAsync(byte[] encryptedData, string key, CancellationToken cancellationToken = default);
    string GenerateKey();
}
