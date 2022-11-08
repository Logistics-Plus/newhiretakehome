using Microsoft.EntityFrameworkCore;

namespace lp.Store;

public class Context : DbContext
{
    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderLine> OrderLines { get; set; }
    public virtual DbSet<Product> Products { get; set; }

    public string DbPath { get; }

    public Context()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "store.db");
    }

    public Context(DbContextOptions<Context> options)
    : base(options)
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "store.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source={DbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.Id)
                .HasDefaultValueSql("newid()");

            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Description)
                .HasMaxLength(200);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(e => e.Id)
                .HasDefaultValueSql("newid()");

            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.CustomerReference)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.Property(e => e.Id)
                .HasDefaultValueSql("newid()");

            entity.Property(e => e.DateCreated)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.Quantity)
                .IsRequired()
                .HasDefaultValue(0);

            entity.Property(e => e.ProductCode)
                .IsRequired();
        });

        SeedData(modelBuilder);
    }

    protected void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasData(
                new Product()
                {
                    Id = Guid.Parse("212984c5-66f7-415e-89e9-92d00e320adf"),
                    DateCreated = DateTime.UtcNow,
                    Code = "WHITETSHIRT-S",
                    Description = "Small plain white T-shirt"
                },
                new Product()
                {
                    Id = Guid.Parse("47da3843-fb3f-4153-ab09-548122a9caee"),
                    DateCreated = DateTime.UtcNow,
                    Code = "WHITETSHIRT-M",
                    Description = "Medium plain white T-shirt"
                },
                new Product()
                {
                    Id = Guid.Parse("cdfbfb09-e8c7-4aa2-9d80-074cf1b5820c"),
                    DateCreated = DateTime.UtcNow,
                    Code = "WHITETSHIRT-L",
                    Description = "Large plain white T-shirt"
                });

        modelBuilder.Entity<Order>()
            .HasData(
                new Order()
                {
                    Id = Guid.Parse("0b4d795b-b83b-432f-a851-1ccbc380e2f0"),
                    DateCreated = DateTime.UtcNow,
                    CustomerReference = "ORD-00000001"
                },
                new Order()
                {
                    Id = Guid.Parse("5d022df0-105d-4a63-a097-c987ce57716c"),
                    DateCreated = DateTime.UtcNow,
                    CustomerReference = "ORD-00000002"
                },
                new Order()
                {
                    Id = Guid.Parse("df3662ab-10fc-46bd-9b95-4dec806bccc3"),
                    DateCreated = DateTime.UtcNow,
                    CustomerReference = "ORD-00000003"
                });

        modelBuilder.Entity<OrderLine>()
            .HasData(
                new OrderLine()
                {
                    Id = Guid.NewGuid(),
                    OrderId = Guid.Parse("0b4d795b-b83b-432f-a851-1ccbc380e2f0"),
                    DateCreated = DateTime.UtcNow,
                    Quantity = 3,
                    ProductCode = "WHITETSHIRT-L"
                },
                new OrderLine()
                {
                    Id = Guid.NewGuid(),
                    OrderId = Guid.Parse("0b4d795b-b83b-432f-a851-1ccbc380e2f0"),
                    DateCreated = DateTime.UtcNow,
                    Quantity = 1,
                    ProductCode = "WHITETSHIRT-M"
                },
                new OrderLine()
                {
                    Id = Guid.NewGuid(),

                    OrderId = Guid.Parse("5d022df0-105d-4a63-a097-c987ce57716c"),
                    DateCreated = DateTime.UtcNow,
                    Quantity = 980,
                    ProductCode = "WHITETSHIRT-M"
                },
                new OrderLine()
                {
                    Id = Guid.NewGuid(),

                    OrderId = Guid.Parse("5d022df0-105d-4a63-a097-c987ce57716c"),
                    DateCreated = DateTime.UtcNow,
                    Quantity = 523,
                    ProductCode = "WHITETSHIRT-S"
                },
                new OrderLine()
                {
                    Id = Guid.NewGuid(),

                    OrderId = Guid.Parse("5d022df0-105d-4a63-a097-c987ce57716c"),
                    DateCreated = DateTime.UtcNow,
                    Quantity = 22,
                    ProductCode = "WHITETSHIRT-L"
                },
                new OrderLine()
                {
                    Id = Guid.NewGuid(),

                    OrderId = Guid.Parse("df3662ab-10fc-46bd-9b95-4dec806bccc3"),
                    DateCreated = DateTime.UtcNow,
                    Quantity = 101,
                    ProductCode = "WHITETSHIRT-L"
                });
    }
}