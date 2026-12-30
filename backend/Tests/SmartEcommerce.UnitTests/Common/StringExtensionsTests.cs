namespace SmartEcommerce.UnitTests.Common;

public sealed class StringExtensionsTests
{
    [Fact]
    public void NormalizeLower_ShouldTrimAndLowercaseUsingInvariantCulture()
    {
        var result = "  Buyer@Example.COM \t".NormalizeLower();

        Assert.Equal("buyer@example.com", result);
    }

    [Fact]
    public void NormalizeUpper_ShouldTrimAndUppercaseUsingInvariantCulture()
    {
        var result = "  kb-01-pro \n".NormalizeUpper();

        Assert.Equal("KB-01-PRO", result);
    }
}
