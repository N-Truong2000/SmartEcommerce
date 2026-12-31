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

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData(" ", false)]
    [InlineData("abc", false)]
    public void IsNullOrEmpty_ShouldReturnExpectedResult(string? value, bool expected)
    {
        Assert.Equal(expected, value.IsNullOrEmpty());
        Assert.Equal(!expected, value.IsNotNullOrEmpty());
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("   \t\n", true)]
    [InlineData("abc", false)]
    public void IsNullOrWhiteSpace_ShouldReturnExpectedResult(string? value, bool expected)
    {
        Assert.Equal(expected, value.IsNullOrWhiteSpace());
        Assert.Equal(!expected, value.IsNotNullOrWhiteSpace());
    }

    [Theory]
    [InlineData("S256", "s256", true)]
    [InlineData("plain", "PLAIN", true)]
    [InlineData("abc", "def", false)]
    [InlineData(null, null, true)]
    [InlineData(null, "a", false)]
    [InlineData("a", null, false)]
    public void EqualsIgnoreCase_ShouldCompareOrdinalIgnoreCase(string? value, string? other, bool expected)
    {
        Assert.Equal(expected, value.EqualsIgnoreCase(other));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("  \t ", null)]
    [InlineData("  abc  ", "abc")]
    public void TrimToNull_ShouldReturnTrimmedStringOrNull(string? value, string? expected)
    {
        Assert.Equal(expected, value.TrimToNull());
    }
}
