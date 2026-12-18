using System.Globalization;

namespace ChurchOrganizationSystem.Services;

public static class CurrencyFormatter
{
    public static string Format(decimal amount, int decimalPlaces = 2) =>
        $"₱{amount.ToString($"N{decimalPlaces}", CultureInfo.InvariantCulture)}";
}
