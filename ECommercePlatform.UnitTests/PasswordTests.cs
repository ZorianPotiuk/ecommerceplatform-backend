using ECommercePlatform.Infrastructure.Services.PasswordHasher;
namespace ECommercePlatform.UnitTests;
public class PasswordTests
{
    [Fact] public void Hash_verifies_only_the_correct_password()
    {
        var hasher = new PasswordHasher(); var hash = hasher.Generate("Test-password!123");
        Assert.NotEqual("Test-password!123", hash);
        Assert.True(hasher.Verify("Test-password!123", hash));
        Assert.False(hasher.Verify("wrong-password", hash));
    }
    [Fact] public void Equal_passwords_have_different_salted_hashes()
    {
        var hasher = new PasswordHasher();
        Assert.NotEqual(hasher.Generate("Test-password!123"), hasher.Generate("Test-password!123"));
    }
}
