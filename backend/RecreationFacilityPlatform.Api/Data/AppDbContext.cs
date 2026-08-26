using Microsoft.EntityFrameworkCore;
using RecreationFacilityPlatform.Api.Models;

namespace RecreationFacilityPlatform.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Location> Locations => Set<Location>();
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Inspection> Inspections => Set<Inspection>();
    public DbSet<InspectionChecklistItem> InspectionChecklistItems => Set<InspectionChecklistItem>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Locations ----
        modelBuilder.Entity<Location>(e =>
        {
            e.ToTable("Locations");
            e.HasKey(x => x.LocationId);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Address).HasMaxLength(300);
            e.Property(x => x.LocationType).HasMaxLength(50).IsRequired();
        });

        // ---- Asset Categories ----
        modelBuilder.Entity<AssetCategory>(e =>
        {
            e.ToTable("AssetCategories");
            e.HasKey(x => x.CategoryId);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(300);
        });

        // ---- Assets ----
        modelBuilder.Entity<Asset>(e =>
        {
            e.ToTable("Assets");
            e.HasKey(x => x.AssetId);
            e.Property(x => x.AssetTag).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.AssetTag).IsUnique();
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Manufacturer).HasMaxLength(150);
            e.Property(x => x.Model).HasMaxLength(150);
            e.Property(x => x.SerialNumber).HasMaxLength(150);
            e.Property(x => x.PurchaseCost).HasColumnType("decimal(12,2)");
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            e.Property(x => x.Notes).HasMaxLength(1000);

            e.HasOne(x => x.Category)
                .WithMany(c => c.Assets)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Location)
                .WithMany(l => l.Assets)
                .HasForeignKey(x => x.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Inspections ----
        modelBuilder.Entity<Inspection>(e =>
        {
            e.ToTable("Inspections");
            e.HasKey(x => x.InspectionId);
            e.Property(x => x.InspectorName).HasMaxLength(150).IsRequired();
            e.Property(x => x.InspectionType).HasMaxLength(30).IsRequired();
            e.Property(x => x.OverallResult).HasMaxLength(20).IsRequired();
            e.Property(x => x.Notes).HasMaxLength(1000);

            e.HasOne(x => x.Asset)
                .WithMany(a => a.Inspections)
                .HasForeignKey(x => x.AssetId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Inspection Checklist Items ----
        modelBuilder.Entity<InspectionChecklistItem>(e =>
        {
            e.ToTable("InspectionChecklistItems");
            e.HasKey(x => x.ChecklistItemId);
            e.Property(x => x.ItemDescription).HasMaxLength(300).IsRequired();
            e.Property(x => x.Comments).HasMaxLength(500);

            e.HasOne(x => x.Inspection)
                .WithMany(i => i.ChecklistItems)
                .HasForeignKey(x => x.InspectionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- Work Orders ----
        modelBuilder.Entity<WorkOrder>(e =>
        {
            e.ToTable("WorkOrders");
            e.HasKey(x => x.WorkOrderId);
            e.Property(x => x.WorkOrderNumber).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.WorkOrderNumber).IsUnique();
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.Priority).HasMaxLength(20).IsRequired();
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            e.Property(x => x.AssignedTo).HasMaxLength(150);
            e.Property(x => x.EstimatedCost).HasColumnType("decimal(12,2)");
            e.Property(x => x.ActualCost).HasColumnType("decimal(12,2)");

            e.HasOne(x => x.Asset)
                .WithMany(a => a.WorkOrders)
                .HasForeignKey(x => x.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.RelatedInspection)
                .WithMany(i => i.WorkOrders)
                .HasForeignKey(x => x.RelatedInspectionId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
