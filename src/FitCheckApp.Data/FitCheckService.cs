using FitCheckApp.Core;
using Microsoft.EntityFrameworkCore;

namespace FitCheckApp.Data;

/// <summary>
/// Reads and writes for the app: a short-lived DbContext per call, and rule violations surface as
/// <see cref="InvalidOperationException"/> with a user-facing message.
/// </summary>
public partial class FitCheckService(IDbContextFactory<FitCheckDbContext> dbFactory, TimeProvider? clock = null)
{
    public DateOnly Today => DateOnly.FromDateTime((clock ?? TimeProvider.System).GetLocalNow().DateTime);

    // ---- Applications ----

    /// <summary>Every application, by name.</summary>
    public async Task<List<Application>> GetApplicationsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return (await db.Applications.AsNoTracking().ToListAsync()).OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public async Task<Application?> GetApplicationAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Applications.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
    }

    /// <summary>Creates or updates an application. Names are unique (ignoring case).</summary>
    public async Task<int> SaveApplicationAsync(ApplicationDraft draft)
    {
        if (draft.Validate() is { } error) throw new InvalidOperationException(error);
        await using var db = await dbFactory.CreateDbContextAsync();
        var name = draft.Name.Trim();
        if (await db.Applications.AnyAsync(a => a.Id != draft.Id && a.Name == name))
            throw new InvalidOperationException($"There's already an application named “{name}”.");
        Application app;
        if (draft.IsNew)
        {
            app = db.Applications.Add(new Application { CreatedAt = DateTime.UtcNow }).Entity;
        }
        else
        {
            app = await db.Applications.FirstOrDefaultAsync(a => a.Id == draft.Id) ?? throw NotFound("Application");
            // Moving it to the category it was added to makes the added row redundant.
            if (app.Category != draft.Category)
                await db.ComparisonMembers.Where(m => m.ApplicationId == app.Id && m.Category == draft.Category).ExecuteDeleteAsync();
        }
        draft.ApplyTo(app);
        app.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return app.Id;
    }

    /// <summary>What deleting an application would remove: its ratings and prices.</summary>
    public async Task<(int Ratings, int Prices)> CountApplicationDataAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return (await db.FeatureAssessments.CountAsync(a => a.ApplicationId == id), await db.PricingLines.CountAsync(l => l.ApplicationId == id));
    }

    /// <summary>Deletes an application with its ratings and prices. A fit check that chose it keeps its answer, without the choice.</summary>
    public async Task DeleteApplicationAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        if (await db.Applications.FindAsync(id) is not { } app) return;
        foreach (var f in await db.FitChecks.Where(f => f.ChosenApplicationId == id).ToListAsync()) (f.ChosenApplicationId, f.OverrideReason) = (null, null);
        db.Applications.Remove(app);
        await db.SaveChangesAsync();
    }

    // ---- Helpers ----

    private static InvalidOperationException NotFound(string what) => new($"{what} not found. It may have been deleted.");
}
