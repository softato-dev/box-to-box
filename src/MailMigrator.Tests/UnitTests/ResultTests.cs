using MailMigrator.Core.Common;
using Xunit;

namespace MailMigrator.Tests.UnitTests;

public class ResultTests
{
    [Fact]
    public void SuccessResult_HasIsSuccessTrue()
    {
        // Act
        var result = Result<string>.Success("test value");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("test value", result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void FailureResult_HasIsSuccessFalse()
    {
        // Act
        var result = Result<string>.Failure("Something went wrong");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Something went wrong", result.Error);
        Assert.Null(result.Value);
    }

    [Fact]
    public void VoidSuccessResult_HasIsSuccessTrue()
    {
        // Act
        var result = Result.Success();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
    }
}
