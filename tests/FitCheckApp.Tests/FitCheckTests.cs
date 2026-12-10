using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using FitCheckApp.Core;
using FitCheckApp.Data;

namespace Roadmapper.Tests;

/// <summary>How a fit check picks an application (no database).</summary>
public class FitCheckEngineTests
{
    private const FeatureAvailability Y = FeatureAvailability.Yes, P = FeatureAvailability.Partial, N = FeatureAvailability.No;
    private const int OpenDock = 1, Kaleris = 2, YardView = 3;
    private const int Scheduling = 10, YardCheck = 11, Gate = 12, Rtls = 13;

    /// <summary>A YMS comparison: OpenDock, Kaleris and YardView rated on four features, from rows of (feature, OpenDock, Kaleris, YardView).</summary>
    private static CapabilityMatrix Matrix(params (int Feature, FeatureAvailability? OpenDock, FeatureAvailability? Kaleris, FeatureAvailability? YardView)[] rows)
        => Matrix(null, rows);

    private static CapabilityMatrix Matrix(IEnumerable<PricingLine>? pricing, params (int Feature, FeatureAvailability? OpenDock, FeatureAvailability? Kaleris, FeatureAvailability? YardView)[] rows)
    {
        var apps = new[]
        {
            new Application { Id = OpenDock, Name = "OpenDock", Category = AppCategory.YMS },
            new Application { Id = Kaleris, Name = "Kaleris", Category = AppCategory.YMS },
            new Application { Id = YardView, Name = "YardView", Category = AppCategory.YMS },
        };
        var features = new[] { (Scheduling, "Dock scheduling"), (YardCheck, "Yard check"), (Gate, "Gate check-in"), (Rtls, "RTLS") }
            .Select((f, i) => new CapabilityFeature { Id = f.Item1, Name = f.Item2, Category = AppCategory.YMS, SortOrder = i }).ToList();
        var ratings = rows.SelectMany(r => new[] { (r.Feature, OpenDock, r.OpenDock), (r.Feature, Kaleris, r.Kaleris), (r.Feature, YardView, r.YardView) })
            .Where(x => x.Item3 is not null)
            .Select(x => new FeatureAssessment { FeatureId = x.Item1, ApplicationId = x.Item2, Availability = x.Item3 }).ToList();
        return CapabilityMatrix.Build(AppCategory.YMS, features, apps, [], ratings, pricing: pricing);
    }

    private static Dictionary<int, FeatureImportance> Needs(params (int Feature, FeatureImportance Importance)[] needs) => needs.ToDictionary(n => n.Feature, n => n.Importance);

    [Fact]
    public void The_standard_wins_when_it_has_every_must_have_and_nothing_is_clearly_better()
    {
        var m = Matrix((Scheduling, Y, Y, Y), (YardCheck, P, Y, Y), (Gate, Y, Y, N));
        var r = FitCheckEngine.Evaluate(m, Needs((Scheduling, FeatureImportance.MustHave), (YardCheck, FeatureImportance.NiceToHave), (Gate, FeatureImportance.Important)), OpenDock);

        Assert.Equal(FitVerdict.UseStandard, r.Verdict);
        Assert.Equal(OpenDock, r.Recommended!.Id);
        Assert.Equal("Use OpenDock, the standard", r.Headline);
        // OpenDock: 3 + 0.5 + 3 of 7 = 93; Kaleris 100: 7 more, short of the 10-point margin.
        Assert.Equal(93, r.ScoreOf(OpenDock)!.Rounded);
        Assert.Equal(100, r.ScoreOf(Kaleris)!.Rounded);
        Assert.Contains(r.Reasons, x => x.Contains("Kaleris scores 100") && x.Contains("short of the 10 points"));
    }

    [Fact]
    public void Another_application_wins_when_it_beats_the_standard_by_the_margin()
    {
        var m = Matrix((Scheduling, Y, Y, Y), (YardCheck, N, Y, N), (Rtls, N, Y, N));
        var needs = Needs((Scheduling, FeatureImportance.MustHave), (YardCheck, FeatureImportance.Important), (Rtls, FeatureImportance.Important));
        var r = FitCheckEngine.Evaluate(m, needs, OpenDock);

        Assert.Equal(FitVerdict.Switch, r.Verdict);
        Assert.Equal(Kaleris, r.Recommended!.Id);
        Assert.Equal("Use Kaleris instead of OpenDock", r.Headline);
        Assert.Contains(r.Reasons, x => x.StartsWith("Yard check: Yes vs No for OpenDock (Important)"));

        // A margin above the gap (100 vs 33) keeps the standard.
        Assert.Equal(FitVerdict.UseStandard, FitCheckEngine.Evaluate(m, needs, OpenDock, margin: 70).Verdict);
    }

    [Fact]
    public void A_standard_missing_a_must_have_is_replaced_and_the_reason_says_so()
    {
        var m = Matrix((Scheduling, Y, Y, Y), (Gate, P, N, Y));
        var r = FitCheckEngine.Evaluate(m, Needs((Scheduling, FeatureImportance.MustHave), (Gate, FeatureImportance.MustHave)), OpenDock);

        Assert.Equal(FitVerdict.Switch, r.Verdict);
        Assert.Equal(YardView, r.Recommended!.Id);
        Assert.Contains(r.Reasons, x => x.Contains("OpenDock (the standard) misses a must-have: Gate check-in (only partial)"));
        Assert.False(r.ScoreOf(OpenDock)!.Qualifies);
        Assert.False(r.ScoreOf(Kaleris)!.Qualifies);
        // Qualifying applications rank first.
        Assert.Equal(YardView, r.Ranking[0].App.Id);
    }

    [Fact]
    public void Not_rated_must_haves_rule_an_application_out_and_are_flagged()
    {
        var m = Matrix((Scheduling, Y, null, Y), (YardCheck, Y, Y, Y));
        var r = FitCheckEngine.Evaluate(m, Needs((Scheduling, FeatureImportance.MustHave), (YardCheck, FeatureImportance.Important)), OpenDock);

        var kaleris = r.ScoreOf(Kaleris)!;
        Assert.False(kaleris.Qualifies);
        Assert.Equal("not rated", kaleris.Misses.Single().Reason);
        Assert.Contains(r.Warnings, w => w.StartsWith("Kaleris isn't rated on 1 of the 2"));
    }

    [Fact]
    public void When_nothing_has_every_must_have_the_closest_is_named()
    {
        var m = Matrix((Scheduling, Y, N, N), (Rtls, N, Y, P));
        var r = FitCheckEngine.Evaluate(m, Needs((Scheduling, FeatureImportance.MustHave), (Rtls, FeatureImportance.MustHave)), OpenDock);

        Assert.Equal(FitVerdict.NoneQualify, r.Verdict);
        Assert.Null(r.Recommended);
        Assert.Contains(r.Reasons, x => x.StartsWith("Closest: OpenDock, missing 1 of 2 must-haves: RTLS (doesn't have it)"));
    }

    [Fact]
    public void Without_a_standard_the_best_fit_wins_and_near_ties_go_to_the_cheaper()
    {
        var m = Matrix((Scheduling, Y, Y, Y), (YardCheck, P, Y, Y), (Gate, N, Y, Y), (Rtls, N, Y, P));
        var needs = Needs((Scheduling, FeatureImportance.MustHave), (YardCheck, FeatureImportance.Important), (Gate, FeatureImportance.Important),
            (Rtls, FeatureImportance.NiceToHave));
        var r = FitCheckEngine.Evaluate(m, needs, standardAppId: null);
        Assert.Equal(FitVerdict.BestFit, r.Verdict);
        Assert.Equal(Kaleris, r.Recommended!.Id); // 100 vs YardView's 95 (outside the tie band)

        // Kaleris and YardView both have everything: tied, and YardView costs less.
        PricingLine Price(int app, decimal p) => new() { Category = AppCategory.YMS, ApplicationId = app, Label = "Subscription", Basis = PricingBasis.Site, UnitPrice = p };
        var priced = Matrix([Price(Kaleris, 2000), Price(YardView, 900), Price(OpenDock, 500)],
            (Scheduling, Y, Y, Y), (YardCheck, P, Y, Y), (Gate, N, Y, Y), (Rtls, N, Y, Y));
        var tie = FitCheckEngine.Evaluate(priced, needs, null);
        Assert.Equal(YardView, tie.Recommended!.Id);
        Assert.Contains(tie.Reasons, x => x.Contains("YardView costs less: $900 vs $2,000 a month"));
    }

    [Fact]
    public void Equal_fits_are_named_and_one_already_in_use_goes_first()
    {
        var apps = new[]
        {
            new Application { Id = 1, Name = "Kaleris", Category = AppCategory.YMS, Status = LifecycleStatus.Evaluating },
            new Application { Id = 2, Name = "Blue Yonder YMS", Category = AppCategory.YMS, Status = LifecycleStatus.Active },
            new Application { Id = 3, Name = "OpenDock", Category = AppCategory.YMS, Status = LifecycleStatus.Active },
        };
        var f = new CapabilityFeature { Id = 1, Name = "RTLS", Category = AppCategory.YMS };
        var ratings = new[] { (1, Y), (2, Y), (3, N) }.Select(x => new FeatureAssessment { FeatureId = 1, ApplicationId = x.Item1, Availability = x.Item2 });
        var m = CapabilityMatrix.Build(AppCategory.YMS, [f], apps, [], ratings);

        var r = FitCheckEngine.Evaluate(m, Needs((1, FeatureImportance.MustHave)), standardAppId: 3);
        Assert.Equal("Blue Yonder YMS", r.Recommended!.Name);
        Assert.Contains("Kaleris fits as well; Blue Yonder YMS is already in use (Active), the others aren't.", r.Reasons);
    }

    [Fact]
    public void Nothing_marked_gives_no_answer_yet()
    {
        var r = FitCheckEngine.Evaluate(Matrix((Scheduling, Y, Y, Y)), Needs(), OpenDock);
        Assert.Equal(FitVerdict.NothingSelected, r.Verdict);
        Assert.Null(r.Recommended);
        Assert.Equal(0, r.Needed);
    }

    [Fact]
    public void Drafts_need_a_name_and_a_reason_for_an_override()
    {
        Assert.NotNull(new FitCheckDraft { Name = " " }.Validate());
        Assert.Null(new FitCheckDraft { Name = "Oatly Ogden" }.Validate());
        Assert.NotNull(new FitCheckDraft { Name = "Oatly Ogden", ChosenApplicationId = 3 }.Validate());
        Assert.Null(new FitCheckDraft { Name = "Oatly Ogden", ChosenApplicationId = 3, OverrideReason = "Customer runs it elsewhere" }.Validate());
        Assert.NotNull(FitRules.ValidateMargin(-1));
        Assert.NotNull(FitRules.ValidateMargin(FitRules.MaxMargin + 1));
    }

    [Fact]
    public void With_combinations_allowed_two_applications_cover_what_neither_has_alone()
    {
        // OpenDock and Kaleris schedule docks; only YardView checks in at the gate.
        var m = Matrix((Scheduling, Y, Y, N), (Gate, N, N, Y), (YardCheck, P, Y, N));
        var needs = Needs((Scheduling, FeatureImportance.MustHave), (Gate, FeatureImportance.MustHave), (YardCheck, FeatureImportance.NiceToHave));
        Assert.Equal(FitVerdict.NoneQualify, FitCheckEngine.Evaluate(m, needs, OpenDock).Verdict);

        var r = FitCheckEngine.Evaluate(m, needs, OpenDock, allowMultiple: true);
        Assert.Equal(FitVerdict.Combination, r.Verdict);
        // Kaleris + YardView fits a little better (yard check Yes vs Partial), not by the margin: the standard stays in.
        Assert.Equal([OpenDock, YardView], r.Combination!.Members.Select(x => x.App.Id));
        Assert.Equal("Use OpenDock + YardView together", r.Headline);
        Assert.Equal(OpenDock, r.Recommended!.Id);
        Assert.True(r.Uses(YardView));
        Assert.False(r.Uses(Kaleris));
        Assert.Equal(["Dock scheduling", "Yard check"], r.Combination.Members[0].Covers.Select(c => c.Feature.Name));
        Assert.Equal(["Gate check-in"], r.Combination.Members[1].Covers.Select(c => c.Feature.Name));
        // 3 + 3 + 0.5 of 7.
        Assert.Equal(93, r.Combination.Rounded);
        Assert.Contains(r.Reasons, x => x == "YardView adds Gate check-in.");
    }

    [Fact]
    public void With_combinations_allowed_one_application_that_fits_is_still_the_answer()
    {
        var m = Matrix((Scheduling, Y, Y, Y), (YardCheck, N, Y, N), (Rtls, N, Y, N));
        var needs = Needs((Scheduling, FeatureImportance.MustHave), (YardCheck, FeatureImportance.Important), (Rtls, FeatureImportance.Important));
        var r = FitCheckEngine.Evaluate(m, needs, OpenDock, allowMultiple: true);
        Assert.Equal(FitVerdict.Switch, r.Verdict);
        Assert.Null(r.Combination);
    }

    [Fact]
    public void A_combination_without_the_standard_wins_only_by_the_margin()
    {
        var m = Matrix((Scheduling, Y, Y, N), (Gate, N, N, Y), (YardCheck, N, Y, N), (Rtls, N, Y, N));
        var needs = Needs((Scheduling, FeatureImportance.MustHave), (Gate, FeatureImportance.MustHave), (YardCheck, FeatureImportance.Important), (Rtls, FeatureImportance.NiceToHave));

        // Kaleris + YardView: 100; OpenDock + YardView: 6 of 10 = 60.
        var r = FitCheckEngine.Evaluate(m, needs, OpenDock, allowMultiple: true);
        Assert.Equal([Kaleris, YardView], r.Combination!.Members.Select(x => x.App.Id));
        Assert.Contains(r.Reasons, x => x.Contains("move off the standard"));

        Assert.Equal([OpenDock, YardView], FitCheckEngine.Evaluate(m, needs, OpenDock, margin: 50, allowMultiple: true).Combination!.Members.Select(x => x.App.Id));
    }

    [Fact]
    public void No_combination_helps_when_nothing_has_a_must_have()
    {
        var m = Matrix((Scheduling, Y, Y, N), (Gate, N, P, N));
        var r = FitCheckEngine.Evaluate(m, Needs((Scheduling, FeatureImportance.MustHave), (Gate, FeatureImportance.MustHave)), OpenDock, allowMultiple: true);
        Assert.Equal(FitVerdict.NoneQualify, r.Verdict);
        Assert.Contains(r.Reasons, x => x == "No combination helps: no application fully has Gate check-in.");
    }
}

public sealed class FitCheckServiceTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly FitCheckService _svc;

    public FitCheckServiceTests()
    {
        _connection.Open();
        var factory = new TestDbFactory(new DbContextOptionsBuilder<FitCheckDbContext>().UseSqlite(_connection).Options);
        using (var db = factory.CreateDbContext()) db.Database.Migrate();
        _svc = new FitCheckService(factory);
    }

    public void Dispose() => _connection.Dispose();

    private Task<int> AppAsync(string name) =>
        _svc.SaveApplicationAsync(new ApplicationDraft { Name = name, Category = AppCategory.YMS, Status = LifecycleStatus.Active });

    private async Task<(int OpenDock, int Kaleris, int Scheduling, int Rtls)> SeedAsync()
    {
        var od = await AppAsync("OpenDock");
        var ka = await AppAsync("Kaleris");
        var sched = await _svc.SaveFeatureAsync(new FeatureDraft { Category = AppCategory.YMS, Name = "Dock scheduling" });
        var rtls = await _svc.SaveFeatureAsync(new FeatureDraft { Category = AppCategory.YMS, Name = "RTLS" });
        await _svc.SaveAssessmentAsync(sched, od, FeatureAvailability.Yes, null, null);
        await _svc.SaveAssessmentAsync(sched, ka, FeatureAvailability.Yes, null, null);
        await _svc.SaveAssessmentAsync(rtls, od, FeatureAvailability.No, null, null);
        await _svc.SaveAssessmentAsync(rtls, ka, FeatureAvailability.Yes, null, null);
        await _svc.SetComparisonStandardAsync(AppCategory.YMS, od, 10);
        return (od, ka, sched, rtls);
    }

    [Fact]
    public async Task A_fit_check_is_saved_with_its_answer_and_flags_when_the_answer_changes()
    {
        var (od, ka, sched, rtls) = await SeedAsync();
        Assert.Equal(od, (await _svc.GetComparisonSettingsAsync(AppCategory.YMS)).StandardApplicationId);

        var id = await _svc.SaveFitCheckAsync(new FitCheckDraft
        {
            Category = AppCategory.YMS, Name = "Oatly Ogden", Customer = "  Oatly  ",
            Needs = { [sched] = FeatureImportance.MustHave, [rtls] = FeatureImportance.MustHave },
        });
        var saved = await _svc.GetFitCheckAsync(id);
        Assert.Equal((ka, FitVerdict.Switch), (saved!.RecommendedApplicationId, saved.Verdict));
        Assert.Equal("Oatly", saved.Customer);
        Assert.Equal(["Oatly"], await _svc.GetFitCustomersAsync());
        Assert.Equal(2, saved.Requirements.Count);

        var list = await _svc.GetFitChecksAsync(AppCategory.YMS);
        Assert.False(list.Single().Changed);

        // OpenDock gains RTLS: the answer is the standard again, and the saved check says it changed.
        await _svc.SaveAssessmentAsync(rtls, od, FeatureAvailability.Yes, null, null);
        var after = (await _svc.GetFitChecksAsync(AppCategory.YMS)).Single();
        Assert.Equal(FitVerdict.UseStandard, after.Result.Verdict);
        Assert.True(after.Changed);

        // Lowering a need to Not needed drops its row; deleting a feature drops its needs.
        var draft = FitCheckDraft.From(saved);
        draft.Needs[rtls] = FeatureImportance.NotNeeded;
        await _svc.SaveFitCheckAsync(draft);
        Assert.Single((await _svc.GetFitCheckAsync(id))!.Requirements);
        await _svc.DeleteFeatureAsync(sched);
        Assert.Empty((await _svc.GetFitCheckAsync(id))!.Requirements);
    }

    [Fact]
    public async Task Copies_keep_the_needs_and_an_override_needs_a_reason()
    {
        var (od, _, sched, rtls) = await SeedAsync();
        var id = await _svc.SaveFitCheckAsync(new FitCheckDraft
        {
            Category = AppCategory.YMS, Name = "Hisense Dallas", Customer = "Hisense",
            Needs = { [sched] = FeatureImportance.MustHave, [rtls] = FeatureImportance.Important },
        });

        var copy = await _svc.GetFitCheckAsync(await _svc.CopyFitCheckAsync(id));
        Assert.Equal("Copy of Hisense Dallas", copy!.Name);
        Assert.Equal("Hisense", copy.Customer);
        Assert.Equal(2, copy.Requirements.Count);

        var draft = FitCheckDraft.From((await _svc.GetFitCheckAsync(id))!);
        draft.ChosenApplicationId = od;
        await Assert.ThrowsAsync<InvalidOperationException>(() => _svc.SaveFitCheckAsync(draft));
        draft.OverrideReason = "Already live at their other DCs";
        await _svc.SaveFitCheckAsync(draft);
        var overridden = (await _svc.GetFitCheckAsync(id))!;
        Assert.Equal((od, "Already live at their other DCs"), (overridden.ChosenApplicationId, overridden.OverrideReason));
        Assert.Null((await _svc.GetFitCheckAsync(await _svc.CopyFitCheckAsync(id)))!.ChosenApplicationId);
    }

    [Fact]
    public async Task A_combination_is_saved_with_its_answer()
    {
        var (od, ka, sched, rtls) = await SeedAsync();
        var gate = await _svc.SaveFeatureAsync(new FeatureDraft { Category = AppCategory.YMS, Name = "Gate check-in" });
        await _svc.SaveAssessmentAsync(gate, od, FeatureAvailability.Yes, null, null);
        await _svc.SaveAssessmentAsync(gate, ka, FeatureAvailability.No, null, null);
        // OpenDock has the gate, Kaleris has RTLS: it takes both.
        var id = await _svc.SaveFitCheckAsync(new FitCheckDraft
        {
            Category = AppCategory.YMS, Name = "Hisense Dallas", AllowMultiple = true,
            Needs = { [sched] = FeatureImportance.MustHave, [rtls] = FeatureImportance.MustHave, [gate] = FeatureImportance.MustHave },
        });
        var saved = (await _svc.GetFitCheckAsync(id))!;
        Assert.True(saved.AllowMultiple);
        Assert.Equal((od, FitVerdict.Combination), (saved.RecommendedApplicationId, saved.Verdict));
        var summary = (await _svc.GetFitChecksAsync(AppCategory.YMS)).Single();
        Assert.False(summary.Changed);
        Assert.Equal("Use OpenDock + Kaleris together", summary.Result.Headline);

        // Turned off, no one application qualifies.
        var draft = FitCheckDraft.From(saved);
        draft.AllowMultiple = false;
        await _svc.SaveFitCheckAsync(draft);
        Assert.Equal(FitVerdict.NoneQualify, (await _svc.GetFitCheckAsync(id))!.Verdict);
    }

    [Fact]
    public async Task Applications_have_unique_names_and_deleting_one_takes_its_ratings_and_prices()
    {
        var (od, ka, sched, rtls) = await SeedAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => AppAsync("opendock"));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _svc.SaveApplicationAsync(new ApplicationDraft { Name = "X", Url = "not a link" }));
        await _svc.SavePricingLineAsync(new PricingLineDraft { Category = AppCategory.YMS, ApplicationId = ka, Label = "Subscription", UnitPrice = 500 });
        var id = await _svc.SaveFitCheckAsync(new FitCheckDraft
        {
            Category = AppCategory.YMS, Name = "Oatly", Needs = { [sched] = FeatureImportance.MustHave },
            ChosenApplicationId = ka, OverrideReason = "Customer asked for it",
        });
        Assert.Equal((2, 1), await _svc.CountApplicationDataAsync(ka));

        await _svc.DeleteApplicationAsync(ka);
        Assert.Equal((0, 0), await _svc.CountApplicationDataAsync(ka));
        var check = (await _svc.GetFitCheckAsync(id))!;
        Assert.Equal((null, null), (check.ChosenApplicationId, check.OverrideReason));
        Assert.Equal(["OpenDock"], (await _svc.GetApplicationsAsync()).Select(a => a.Name));

        // The standard can't be an application that's gone.
        await _svc.DeleteApplicationAsync(od);
        Assert.Null((await _svc.GetComparisonSettingsAsync(AppCategory.YMS)).StandardApplicationId);
        _ = rtls;
    }

    private sealed class TestDbFactory(DbContextOptions<FitCheckDbContext> options) : IDbContextFactory<FitCheckDbContext>
    {
        public FitCheckDbContext CreateDbContext() => new(options);
    }
}
