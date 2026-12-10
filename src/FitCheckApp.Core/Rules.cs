namespace FitCheckApp.Core;

/// <summary>Limits shared by the records.</summary>
public static class AppRules
{
    public const int MaxNameLength = 200;
    public const int MaxNotesLength = 4000;
    public const int MaxUrlLength = 2000;

    /// <summary>True for an absolute http(s) address.</summary>
    public static bool IsWebAddress(string url) =>
        Uri.TryCreate(url.Trim(), UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
}

/// <summary>Display names for the enums, shared by the UI and exports.</summary>
public static class AppText
{
    public static string Label(AppCategory c) => c switch
    {
        AppCategory.CustomerPortal => "Customer portal",
        AppCategory.IntegrationPlatform => "Integration platform",
        _ => c.ToString(),
    };

    public static string Label(LifecycleStatus s) => s.ToString();

    public static string Label(FeatureAvailability a) => a.ToString();

    public static string Label(FeatureStrength s) => s.ToString();

    public static string Label(PricingBasis b) => b switch
    {
        PricingBasis.Flat => "Flat",
        PricingBasis.Site => "Per site",
        PricingBasis.User => "Per user",
        PricingBasis.License => "Per license",
        PricingBasis.DockDoor => "Per dock door",
        PricingBasis.Asset => "Per trailer / asset spot",
        PricingBasis.Gate => "Per gate",
        PricingBasis.Lane => "Per gate lane",
        PricingBasis.JockeyUnit => "Per jockey unit",
        PricingBasis.Building => "Per building",
        PricingBasis.Transaction => "Per transaction",
        _ => "Per other unit",
    };

    public static string Label(PriceFrequency f) => f switch { PriceFrequency.OneTime => "One-time", _ => f.ToString() };

    public static string Label(PriceSource s) => s switch { PriceSource.ListPrice => "List price", _ => s.ToString() };
}

internal static class DraftText
{
    public static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
