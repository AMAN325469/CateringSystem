using CateringSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CateringSystem.Data;

/// <summary>
/// Entity Framework Core database context for CateringDB.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("Admin", t =>
                t.HasCheckConstraint("CK_Admin_Email", "[Email] LIKE '_%@_%._%'"));

            entity.HasKey(e => e.AdminId);
            entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.LastLoginAt).HasColumnType("datetime2(0)");

            entity.HasIndex(e => e.Username).IsUnique().HasDatabaseName("IX_Admin_Username");
            entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("IX_Admin_Email");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            var phoneCheck = Database.IsSqlite()
                ? "LENGTH([Phone]) = 10"
                : "LEN([Phone]) = 10 AND [Phone] NOT LIKE '%[^0-9]%'";

            entity.ToTable("Customer", t =>
            {
                t.HasCheckConstraint("CK_Customer_Email", "[Email] LIKE '_%@_%._%'");
                t.HasCheckConstraint("CK_Customer_Phone", phoneCheck);
            });

            entity.HasKey(e => e.CustomerId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("IX_Customer_Email");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Category");
            entity.HasKey(e => e.CategoryId);
            entity.Property(e => e.CategoryName).HasMaxLength(60).IsRequired();

            entity.HasIndex(e => e.CategoryName).IsUnique().HasDatabaseName("IX_Category_CategoryName");
        });

        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.ToTable("MenuItem", t =>
                t.HasCheckConstraint("CK_MenuItem_Price", "[Price] > 0"));

            entity.HasKey(e => e.MenuItemId);
            entity.Property(e => e.ItemName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
            entity.Property(e => e.ImagePath).HasMaxLength(260);

            entity.HasIndex(e => new { e.CategoryId, e.ItemName })
                .IsUnique()
                .HasDatabaseName("IX_MenuItem_CategoryId_ItemName");

            entity.HasOne(e => e.Category)
                .WithMany(c => c.MenuItems)
                .HasForeignKey(e => e.CategoryId)
                .HasConstraintName("FK_MenuItem_Category_CategoryId")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.ToTable("Package", t =>
            {
                t.HasCheckConstraint("CK_Package_Price", "[Price] > 0");
                t.HasCheckConstraint("CK_Package_MinGuests", "[MinGuests] >= 1");
                t.HasCheckConstraint("CK_Package_MaxGuests", "[MaxGuests] >= [MinGuests]");
            });

            entity.HasKey(e => e.PackageId);
            entity.Property(e => e.PackageName).HasMaxLength(60).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");

            entity.HasIndex(e => e.PackageName).IsUnique().HasDatabaseName("IX_Package_PackageName");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Service");
            entity.HasKey(e => e.ServiceId);
            entity.Property(e => e.ServiceName).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
            entity.Property(e => e.ImagePath).HasMaxLength(260);

            entity.HasIndex(e => e.ServiceName).IsUnique().HasDatabaseName("IX_Service_ServiceName");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Booking", t =>
            {
                t.HasCheckConstraint("CK_Booking_Guests", "[Guests] >= 10 AND [Guests] <= 5000");
                t.HasCheckConstraint("CK_Booking_Status", "[Status] IN ('Pending', 'Confirmed', 'Rejected', 'Completed')");
            });

            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.BookingReference).HasMaxLength(30).IsRequired();
            entity.Property(e => e.EventType).HasMaxLength(50).IsRequired();
            entity.Property(e => e.EventDate).HasColumnType("date");
            entity.Property(e => e.Address).HasMaxLength(300).IsRequired();
            entity.Property(e => e.AdditionalRequirements).HasMaxLength(1000);
            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.RowVersion).IsRowVersion();

            entity.HasIndex(e => e.BookingReference).IsUnique().HasDatabaseName("IX_Booking_BookingReference");
            entity.HasIndex(e => e.CustomerId).HasDatabaseName("IX_Booking_CustomerId");
            entity.HasIndex(e => e.PackageId).HasDatabaseName("IX_Booking_PackageId");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_Booking_Status");
            entity.HasIndex(e => e.EventDate).HasDatabaseName("IX_Booking_EventDate");

            entity.HasOne(e => e.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(e => e.CustomerId)
                .HasConstraintName("FK_Booking_Customer_CustomerId")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Package)
                .WithMany(p => p.Bookings)
                .HasForeignKey(e => e.PackageId)
                .HasConstraintName("FK_Booking_Package_PackageId")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            var msgPhoneCheck = Database.IsSqlite()
                ? "[Phone] IS NULL OR LENGTH([Phone]) = 10"
                : "[Phone] IS NULL OR (LEN([Phone]) = 10 AND [Phone] NOT LIKE '%[^0-9]%')";

            entity.ToTable("ContactMessage", t =>
            {
                t.HasCheckConstraint("CK_ContactMessage_Email", "[Email] LIKE '_%@_%._%'");
                t.HasCheckConstraint("CK_ContactMessage_Phone", msgPhoneCheck);
            });

            entity.HasKey(e => e.MessageId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(10);
            entity.Property(e => e.Message).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasIndex(e => e.IsRead).HasDatabaseName("IX_ContactMessage_IsRead");
        });

        SeedData.Apply(modelBuilder);

        if (Database.IsSqlite())
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var createdAt = entityType.FindProperty("CreatedAt");
                if (createdAt is not null)
                {
                    createdAt.SetDefaultValueSql("CURRENT_TIMESTAMP");
                }
            }

            modelBuilder.Entity<Booking>()
                .Property(b => b.RowVersion)
                .ValueGeneratedNever();
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (Database.IsSqlite())
        {
            foreach (var entry in ChangeTracker.Entries<Booking>())
            {
                if (entry.State is EntityState.Added or EntityState.Modified)
                {
                    entry.Entity.RowVersion = Guid.NewGuid().ToByteArray();
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
