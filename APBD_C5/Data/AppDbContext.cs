using APBD_C5.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_C5.Data;

public class AppDbContext : DbContext
{
    public DbSet<PC> PCs { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PCComponent>()
            .HasKey(pc => new { pc.PCId, pc.ComponentCode });

        modelBuilder.Entity<PCComponent>()
            .HasOne(pc => pc.PC)
            .WithMany(p => p.PCComponents)
            .HasForeignKey(pc => pc.PCId);

        modelBuilder.Entity<PCComponent>()
            .HasOne(pc => pc.Component)
            .WithMany(c => c.PCComponents)
            .HasForeignKey(pc => pc.ComponentCode);

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices, Inc.",
                FoundationDate = new DateTime(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 2, Abbreviation = "Intel", FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18)
            },
            new ComponentManufacturer
            {
                Id = 3, Abbreviation = "NVIDIA", FullName = "Nvidia Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Karta Graficzna" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Pamięć Operacyjna" }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU-AMD-01", Name = "AMD Ryzen 5 5600X", Description = "6 rdzeni, 12 wątków, AM4",
                ComponentManufacturersId = 1, ComponentTypesId = 1
            },
            new Component
            {
                Code = "CPU-INT-01", Name = "Intel Core i5-12400F", Description = "6 rdzeni, 12 wątków, LGA1700",
                ComponentManufacturersId = 2, ComponentTypesId = 1
            },
            new Component
            {
                Code = "GPU-NVD-01", Name = "NVIDIA GeForce RTX 3060", Description = "12GB GDDR6",
                ComponentManufacturersId = 3, ComponentTypesId = 2
            }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC
            {
                Id = 1, Name = "Gaming PC", Weight = 12.5f, Warranty = 24, CreatedAt = new DateTime(2023, 10, 1),
                Stock = 15
            },
            new PC
            {
                Id = 2, Name = "Workstation", Weight = 7.2f, Warranty = 36, CreatedAt = new DateTime(2023, 10, 5),
                Stock = 40
            },
            new PC
            {
                Id = 3, Name = "Office PC", Weight = 5.5f, Warranty = 12, CreatedAt = new DateTime(2023, 10, 10),
                Stock = 8
            }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU-AMD-01", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "GPU-NVD-01", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "CPU-INT-01", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "CPU-AMD-01", Amount = 1 }
        );
    }
}