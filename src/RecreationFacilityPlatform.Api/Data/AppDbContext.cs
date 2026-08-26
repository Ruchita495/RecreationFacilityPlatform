using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Location> Locations => Set<Location>();
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<MaintenanceSchedule> MaintenanceSchedules => Set<MaintenanceSchedule>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<InspectionTemplate> InspectionTemplates => Set<InspectionTemplate>();
    public DbSet<InspectionTemplateItem> InspectionTemplateItems => Set<InspectionTemplateItem>();
    public DbSet<Inspection> Inspections => Set<Inspection>();
    public DbSet<InspectionResultItem> InspectionResultItems => Set<InspectionResultItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ----- Asset -----
        modelBuilder.Entity<Asset>(e =>
        {
            e.HasIndex(a => a.AssetTag).IsUnique();               // fast, unique lookup by tag
            e.HasIndex(a => a.Status);                             // "show me all Active assets" is a hot query
            e.HasIndex(a => new { a.CategoryId, a.LocationId });   // common filter combo
            e.Property(a => a.PurchaseCost).HasColumnType("decimal(12,2)");

            e.HasOne(a => a.Category)
                .WithMany(c => c.Assets)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(a => a.Location)
                .WithMany(l => l.Assets)
                .HasForeignKey(a => a.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ----- MaintenanceSchedule -----
        modelBuilder.Entity<MaintenanceSchedule>(e =>
        {
            e.HasIndex(m => m.NextDueDate);   // the generator job scans "what's due?" constantly
            e.HasIndex(m => new { m.AssetId, m.IsActive });

            e.HasOne(m => m.Asset)
                .WithMany(a => a.MaintenanceSchedules)
                .HasForeignKey(m => m.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ----- WorkOrder -----
        modelBuilder.Entity<WorkOrder>(e =>
        {
            e.HasIndex(w => new { w.Status, w.DueDate }); // "open + overdue" board queries
            e.HasIndex(w => w.AssetId);

            e.HasOne(w => w.Asset)
                .WithMany(a => a.WorkOrders)
                .HasForeignKey(w => w.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // NOTE: This must NOT be SetNull. Assets->WorkOrders is already a Cascade
            // path, and Assets->MaintenanceSchedules is also Cascade, so a second
            // Cascade/SetNull path down to WorkOrders via MaintenanceSchedules creates
            // "multiple cascade paths," which SQL Server refuses outright. Restrict
            // breaks the second path; the app-level rule instead is "you can't delete
            // a MaintenanceSchedule that still has work orders pointing at it" (or an
            // Asset delete cascades through Assets->WorkOrders directly regardless).
            e.HasOne(w => w.MaintenanceSchedule)
                .WithMany(m => m.WorkOrders)
                .HasForeignKey(w => w.MaintenanceScheduleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ----- Inspection templates -----
        modelBuilder.Entity<InspectionTemplateItem>(e =>
        {
            e.HasOne(i => i.InspectionTemplate)
                .WithMany(t => t.Items)
                .HasForeignKey(i => i.InspectionTemplateId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InspectionTemplate>(e =>
        {
            e.HasOne(t => t.AssetCategory)
                .WithMany(c => c.InspectionTemplates)
                .HasForeignKey(t => t.AssetCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ----- Inspection -----
        modelBuilder.Entity<Inspection>(e =>
        {
            e.HasIndex(i => new { i.AssetId, i.InspectionDate });

            e.HasOne(i => i.Asset)
                .WithMany(a => a.Inspections)
                .HasForeignKey(i => i.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(i => i.InspectionTemplate)
                .WithMany(t => t.Inspections)
                .HasForeignKey(i => i.InspectionTemplateId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InspectionResultItem>(e =>
        {
            e.HasOne(r => r.Inspection)
                .WithMany(i => i.ResultItems)
                .HasForeignKey(r => r.InspectionId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(r => r.InspectionTemplateItem)
                .WithMany()
                .HasForeignKey(r => r.InspectionTemplateItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ----- Seed data: enough to explore the API immediately after first run -----
        modelBuilder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "Main Pool - Pump Room", Building = "Aquatics Centre", Floor = "B1" },
            new Location { Id = 2, Name = "Gymnasium A", Building = "Main Building", Floor = "1" },
            new Location { Id = 3, Name = "Outdoor Playground", Building = "Grounds", Floor = "N/A" }
        );

        modelBuilder.Entity<AssetCategory>().HasData(
            new AssetCategory { Id = 1, Name = "Pool Equipment", Description = "Pumps, filters, chemical feeders" },
            new AssetCategory { Id = 2, Name = "Fitness Equipment", Description = "Cardio and strength machines" },
            new AssetCategory { Id = 3, Name = "Playground", Description = "Outdoor play structures" }
        );

        modelBuilder.Entity<InspectionTemplate>().HasData(
            new InspectionTemplate { Id = 1, Name = "Playground Safety Checklist", AssetCategoryId = 3 }
        );

        modelBuilder.Entity<InspectionTemplateItem>().HasData(
            new InspectionTemplateItem { Id = 1, InspectionTemplateId = 1, ItemDescription = "Guardrails secure and undamaged", SortOrder = 1 },
            new InspectionTemplateItem { Id = 2, InspectionTemplateId = 1, ItemDescription = "No sharp edges or exposed bolts", SortOrder = 2 },
            new InspectionTemplateItem { Id = 3, InspectionTemplateId = 1, ItemDescription = "Surfacing material at safe depth", SortOrder = 3 }
        );
    }
}
