using Xunit;
using SchoolApi.Data;

namespace SchoolApi.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_IsNotPlainText_AndVerifies()
    {
        var hash = PasswordHasher.Hash("S3cret!pass");
        Assert.DoesNotContain("S3cret!pass", hash);
        Assert.True(PasswordHasher.Verify("S3cret!pass", hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse() =>
        Assert.False(PasswordHasher.Verify("wrong", PasswordHasher.Hash("S3cret!pass")));

    [Fact]
    public void Hash_SamePasswordTwice_ProducesDifferentHashes_DueToSalt() =>
        Assert.NotEqual(PasswordHasher.Hash("abc12345"), PasswordHasher.Hash("abc12345"));

    [Fact]
    public void Verify_MalformedStoredValue_ReturnsFalse() =>
        Assert.False(PasswordHasher.Verify("x", "not-a-valid-hash"));
}
