using System.Security.Cryptography;
using MailMigrator.Core.Common;

namespace MailMigrator.Core.Services;

/// <summary>
/// Provides AES-256 encryption for email data at rest.
/// </summary>
public class EncryptionService : IEncryptionService
{
    private const int KeySize = 256;
    private const int BlockSize = 128;

    public string GenerateKey()
    {
        using var rng = RandomNumberGenerator.Create();
        var keyBytes = new byte[KeySize / 8];
        rng.GetBytes(keyBytes);
        return Convert.ToBase64String(keyBytes);
    }

    public async Task<byte[]> EncryptAsync(byte[] data, string key, CancellationToken cancellationToken = default)
    {
        var keyBytes = Convert.FromBase64String(key);
        using var aes = Aes.Create();
        aes.KeySize = KeySize;
        aes.BlockSize = BlockSize;
        aes.Key = keyBytes;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var msEncrypt = new MemoryStream();
        // Prepend IV to encrypted data
        msEncrypt.Write(aes.IV, 0, aes.IV.Length);
        using var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
        await csEncrypt.WriteAsync(data, 0, data.Length, cancellationToken);
        csEncrypt.FlushFinalBlock();
        return msEncrypt.ToArray();
    }

    public async Task<byte[]> DecryptAsync(byte[] encryptedData, string key, CancellationToken cancellationToken = default)
    {
        var keyBytes = Convert.FromBase64String(key);
        using var aes = Aes.Create();
        aes.KeySize = KeySize;
        aes.BlockSize = BlockSize;
        aes.Key = keyBytes;

        // Extract IV from beginning of encrypted data
        var iv = new byte[aes.BlockSize / 8];
        Array.Copy(encryptedData, 0, iv, 0, iv.Length);
        aes.IV = iv;

        var encryptedContent = new byte[encryptedData.Length - iv.Length];
        Array.Copy(encryptedData, iv.Length, encryptedContent, 0, encryptedContent.Length);

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        using var msDecrypt = new MemoryStream(encryptedContent);
        using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
        using var resultStream = new MemoryStream();
        await csDecrypt.CopyToAsync(resultStream, cancellationToken);
        return resultStream.ToArray();
    }
}
