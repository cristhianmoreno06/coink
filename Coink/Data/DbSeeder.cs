using Coink.Models;
using Microsoft.EntityFrameworkCore;

namespace Coink.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(CoinkDbContext db)
    {
        // Ya está sembrado
        if (await db.Countries.AnyAsync()) return;

        db.Countries.Add(new Country { Id = 1, Name = "Colombia" });

        db.Departments.AddRange(
            new Department { Id = 10, Name = "Antioquia", CountryId = 1 },
            new Department { Id = 11, Name = "Cundinamarca", CountryId = 1 }
        );

        db.Municipalities.AddRange(
            new Municipality { Id = 100, Name = "Medellín", DepartmentId = 10 },
            new Municipality { Id = 200, Name = "Bogotá D.C.", DepartmentId = 11 }
        );

        await db.SaveChangesAsync();
    }
}