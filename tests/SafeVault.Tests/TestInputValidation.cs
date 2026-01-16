namespace SafeVault.Tests;

using SafeVault.Api.Helpers;

public class TestInputValidation
{
    [Fact]
    public void TestForSQLInjection()
    {
        // Simulate SQL injection attempt
        string maliciousInput = "admin'; DROP TABLE Users;--";
        string sanitized = InputSanitizer.Sanitize(maliciousInput);
        // Should not contain SQL meta-characters or dangerous keywords
        Assert.DoesNotContain("'", sanitized);
        Assert.DoesNotContain(";", sanitized);
        Assert.DoesNotContain("DROP", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("--", sanitized);
    }

    [Fact]
    public void TestForXSS()
    {
        // Simulate XSS attack
        string maliciousInput = "<script>alert('XSS');</script>onerror=alert(1)";
        string sanitized = InputSanitizer.Sanitize(maliciousInput);
        // Should not contain script tags or event handlers
        Assert.DoesNotContain("<script>", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("</script>", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onerror", sanitized, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("alert", sanitized, StringComparison.OrdinalIgnoreCase);
    }
}
