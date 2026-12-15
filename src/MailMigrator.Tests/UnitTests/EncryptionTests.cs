using MailMigrator.Core.Services;
using Xunit;

namespace MailMigrator.Tests.UnitTests;

public class EncryptionTests
{
    [Fact]
    public async Task EncryptAndDecrypt_ReturnsOriginalData()
    {
        // Arrange
        var service = new EncryptionService();
        var key = service.GenerateKey();
        var originalData = System.Text.Encoding.UTF8.GetBytes("Test email content");

        // Act
        var encrypted = await service.EncryptAsync(originalData, key);
        var decrypted = await service.DecryptAsync(encrypted, key);

        // Assert
        Assert.Equal(originalData, decrypted);
    }

    [Fact]
    public void GenerateKey_ReturnsValidBase64()
    {
        // Arrange
        var service = new EncryptionService();

        // Act
        var key = service.GenerateKey();

        // Assert
        Assert.NotNull(key);
        var bytes = Convert.FromBase64String(key);
        Assert.Equal(32, bytes.Length); // 256 bits
    }

    [Fact]
    public async Task DifferentKeys_ProduceDifferentResults()
    {
        // Arrange
        var service = new EncryptionService();
        var data = System.Text.Encoding.UTF8.GetBytes("Test data");
        var key1 = service.GenerateKey();
        var key2 = service.GenerateKey();

        // Act
        var encrypted1 = await service.EncryptAsync(data, key1);
        var encrypted2 = await service.EncryptAsync(data, key2);

        // Assert
        Assert.NotEqual(encrypted1, encrypted2);
    }
}
