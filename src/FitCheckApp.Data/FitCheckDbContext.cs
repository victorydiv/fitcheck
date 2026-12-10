using FitCheckApp.Core;
using Microsoft.EntityFrameworkCore;

namespace FitCheckApp.Data;

public class FitCheckDbContext(DbContextOptions<FitCheckDbContext> options) : DbContext(options)
{
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<CapabilityFeature> CapabilityFeatures => Set<CapabilityFeature>();
    public DbSet<ComparisonMember> ComparisonMembers => Set<ComparisonMember>();
    public DbSet<FeatureAssessment> FeatureAssessments => Set<FeatureAssessment>();
    public DbSet<PricingLine> PricingLines => Set<PricingLine>();
    public DbSet<SiteProfile> SiteProfiles => Set<SiteProfile>();
    public DbSet<ComparisonSettings> ComparisonSettings => Set<ComparisonSettings>();
    public DbSet<FitCheck> FitChecks => Set<FitCheck>();
    public DbSet<FitRequirement> FitRequirements => Set<FitRequirement>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        const int Name = AppRules.MaxNameLength;

        b.Entity<Application>(e =>
        {
            e.Property(a => a.Name).IsRequired().HasMaxLength(Name).UseCollation("NOCASE");
            e.Property(a => a.Category).HasConversion<string>().HasMaxLength(30);
            e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(a => a.Vendor).HasMaxLength(Name);
            e.Property(a => a.Url).HasMaxLength(AppRules.MaxUrlLength);
            e.Property(a => a.Description).HasMaxLength(AppRules.MaxNotesLength);
            e.HasIndex(a => a.Name).IsUnique();
            e.HasIndex(a => a.Category);
        });

        b.Entity<CapabilityFeature>(e =>
        {
            e.ToTable("CapabilityFeatures");
            e.Property(f => f.Category).HasConversion<string>().HasMaxLength(30);
            e.Property(f => f.Name).IsRequired().HasMaxLength(Name).UseCollation("NOCASE");
            e.Property(f => f.Description).HasMaxLength(1000);
            // One feature of a name per category.
            e.HasIndex(f => new { f.Category, f.Name }).IsUnique();
        });

        b.Entity<ComparisonMember>(e =>
        {
            e.ToTable("ComparisonMembers");
            e.HasKey(m => new { m.Category, m.ApplicationId });
            e.Property(m => m.Category).HasConversion<string>().HasMaxLength(30);
            e.HasOne(m => m.Application).WithMany().HasForeignKey(m => m.ApplicationId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(m => m.ApplicationId);
        });

        b.Entity<FeatureAssessment>(e =>
        {
            e.ToTable("FeatureAssessments");
            e.HasKey(a => new { a.FeatureId, a.ApplicationId });
            e.Property(a => a.Availability).HasConversion<string>().HasMaxLength(10);
            e.Property(a => a.Strength).HasConversion<string>().HasMaxLength(10);
            e.Property(a => a.Note).HasMaxLength(CapabilityRules.MaxNoteLength);
            e.HasOne(a => a.Feature).WithMany(f => f.Assessments).HasForeignKey(a => a.FeatureId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(a => a.Application).WithMany().HasForeignKey(a => a.ApplicationId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(a => a.ApplicationId);
        });

        b.Entity<PricingLine>(e =>
        {
            e.ToTable("PricingLines");
            e.Property(l => l.Category).HasConversion<string>().HasMaxLength(30);
            e.Property(l => l.Label).IsRequired().HasMaxLength(Name);
            e.Property(l => l.Basis).HasConversion<string>().HasMaxLength(20);
            e.Property(l => l.Unit).HasMaxLength(40);
            e.Property(l => l.Frequency).HasConversion<string>().HasMaxLength(20);
            e.Property(l => l.Source).HasConversion<string>().HasMaxLength(20);
            e.Property(l => l.Note).HasMaxLength(CapabilityRules.MaxNoteLength);
            e.HasOne(l => l.Application).WithMany().HasForeignKey(l => l.ApplicationId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(l => new { l.Category, l.ApplicationId });
            e.HasIndex(l => l.ApplicationId);
        });

        b.Entity<SiteProfile>(e =>
        {
            e.ToTable("SiteProfiles");
            e.Property(p => p.Category).HasConversion<string>().HasMaxLength(30);
            e.Property(p => p.Name).IsRequired().HasMaxLength(Name).UseCollation("NOCASE");
            e.Property(p => p.Notes).HasMaxLength(1000);
            e.HasIndex(p => new { p.Category, p.Name }).IsUnique();
        });

        b.Entity<ComparisonSettings>(e =>
        {
            e.ToTable("ComparisonSettings");
            e.HasKey(c => c.Category);
            e.Property(c => c.Category).HasConversion<string>().HasMaxLength(30);
            e.HasOne(c => c.StandardApplication).WithMany().HasForeignKey(c => c.StandardApplicationId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(c => c.StandardApplicationId);
        });

        b.Entity<FitCheck>(e =>
        {
            e.ToTable("FitChecks");
            e.Property(f => f.Category).HasConversion<string>().HasMaxLength(30);
            e.Property(f => f.Name).IsRequired().HasMaxLength(Name);
            e.Property(f => f.Customer).HasMaxLength(Name);
            e.Property(f => f.Notes).HasMaxLength(AppRules.MaxNotesLength);
            e.Property(f => f.Verdict).HasConversion<string>().HasMaxLength(20);
            e.Property(f => f.OverrideReason).HasMaxLength(CapabilityRules.MaxNoteLength);
            e.HasOne(f => f.SiteProfile).WithMany().HasForeignKey(f => f.SiteProfileId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(f => f.ChosenApplication).WithMany().HasForeignKey(f => f.ChosenApplicationId).OnDelete(DeleteBehavior.SetNull);
            // The recommendation as saved; not a foreign key, so a deleted application just reads as "changed".
            e.HasIndex(f => f.Category);
            e.HasIndex(f => f.SiteProfileId);
            e.HasIndex(f => f.ChosenApplicationId);
        });

        b.Entity<FitRequirement>(e =>
        {
            e.ToTable("FitRequirements");
            e.HasKey(r => new { r.FitCheckId, r.FeatureId });
            e.Property(r => r.Importance).HasConversion<string>().HasMaxLength(20);
            e.HasOne(r => r.FitCheck).WithMany(f => f.Requirements).HasForeignKey(r => r.FitCheckId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Feature).WithMany().HasForeignKey(r => r.FeatureId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(r => r.FeatureId);
        });
    }
}
