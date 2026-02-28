using Microsoft.EntityFrameworkCore;
using myApi.Data;
using myApi.Models;

namespace myApi.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Apply any pending migrations automatically
        db.Database.Migrate();

        // Seed only if table is empty
        if (!db.People.Any())
        {
            db.People.Add(new Person { Name = "Default User" });
            db.SaveChanges();
        }
    }
}