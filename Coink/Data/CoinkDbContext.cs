using Coink.Models;
using Microsoft.EntityFrameworkCore;

namespace Coink.Data;

public sealed class CoinkDbContext(DbContextOptions<CoinkDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Municipality> Municipalities => Set<Municipality>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(e =>
        {
            e.ToTable("countries");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Department>(e =>
        {
            e.ToTable("departments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.HasIndex(x => new { x.CountryId, x.Name }).IsUnique();
            e.HasOne(x => x.Country).WithMany(x => x.Departments).HasForeignKey(x => x.CountryId);
        });

        modelBuilder.Entity<Municipality>(e =>
        {
            e.ToTable("municipalities");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.HasIndex(x => new { x.DepartmentId, x.Name }).IsUnique();
            e.HasOne(x => x.Department).WithMany(x => x.Municipalities).HasForeignKey(x => x.DepartmentId);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(20).IsRequired();
            e.Property(x => x.Address).HasMaxLength(250).IsRequired();
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");

            e.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.CountryId);
            e.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId);
            e.HasOne(x => x.Municipality).WithMany().HasForeignKey(x => x.MunicipalityId);
        });
    }
}
