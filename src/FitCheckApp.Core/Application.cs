namespace FitCheckApp.Core;

/// <summary>
/// A system that can be compared and recommended, e.g. OpenDock (YMS). It's compared in its own category's comparison,
/// and can be added to other categories' comparisons too (<see cref="ComparisonMember"/>).
/// </summary>
public class Application
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public AppCategory Category { get; set; } = AppCategory.Other;
    public LifecycleStatus Status { get; set; } = LifecycleStatus.Active;
    /// <summary>Who makes or sells it, e.g. "Kaleris".</summary>
    public string? Vendor { get; set; }
    /// <summary>Optional web address: the product site or login page.</summary>
    public string? Url { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class ApplicationDraft
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public AppCategory Category { get; set; } = AppCategory.Other;
    public LifecycleStatus Status { get; set; } = LifecycleStatus.Active;
    public string? Vendor { get; set; }
    public string? Url { get; set; }
    public string? Description { get; set; }

    public bool IsNew => Id == 0;

    public static ApplicationDraft New(AppCategory category) => new() { Category = category };

    public static ApplicationDraft From(Application a) => new()
    {
        Id = a.Id, Name = a.Name, Category = a.Category, Status = a.Status, Vendor = a.Vendor, Url = a.Url, Description = a.Description,
    };

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Name)) return "Give the application a name.";
        if (Name.Trim().Length > AppRules.MaxNameLength) return $"Name can be at most {AppRules.MaxNameLength} characters.";
        if (Vendor?.Trim().Length > AppRules.MaxNameLength) return $"Vendor can be at most {AppRules.MaxNameLength} characters.";
        if (DraftText.Clean(Url) is { } url && !AppRules.IsWebAddress(url)) return "The web address must start with http:// or https://.";
        if (Url?.Trim().Length > AppRules.MaxUrlLength) return $"The web address can be at most {AppRules.MaxUrlLength} characters.";
        if (Description?.Trim().Length > AppRules.MaxNotesLength) return $"Description can be at most {AppRules.MaxNotesLength} characters.";
        return null;
    }

    public void ApplyTo(Application a)
    {
        a.Name = Name.Trim();
        a.Category = Category;
        a.Status = Status;
        a.Vendor = DraftText.Clean(Vendor);
        a.Url = DraftText.Clean(Url);
        a.Description = DraftText.Clean(Description);
    }
}
