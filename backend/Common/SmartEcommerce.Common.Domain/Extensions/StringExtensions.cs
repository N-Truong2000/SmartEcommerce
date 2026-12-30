namespace SmartEcommerce.Common.Domain.Extensions;

public static class StringExtensions
{
    public static string NormalizeLower(this string value) =>
        value.Trim().ToLowerInvariant();

    public static string NormalizeUpper(this string value) =>
        value.Trim().ToUpperInvariant();
}
