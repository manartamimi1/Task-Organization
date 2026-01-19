using Microsoft.EntityFrameworkCore;
using TaskOrg.Models;

namespace TaskOrg.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<DiaryEntry> Diaries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Make Created auto-filled by PostgreSQL
        modelBuilder.Entity<DiaryEntry>()
            .Property(d => d.Created)
            .HasDefaultValueSql("NOW()");

        // Seed data
        modelBuilder.Entity<DiaryEntry>().HasData(
            new DiaryEntry
            {
                Id = 1,
                Title = "Went Hiking",
                Content = "The hiking in the morning with Joe and will take 3 hours"
                // Created is automatically filled in the database
            },
            new DiaryEntry
            {
                Id = 2,
                Title = "Morning Jog",
                Content = "Went jogging in the park, felt refreshed"
            },
            new DiaryEntry
            {
                Id = 3,
                Title = "Studying",
                Content = "Finish all the slides"
            }
        );
    }
}

//steps to add a table 
//1.Create a Model class
//2.create Data folder and AppDbContext
//3.register the DbContext in program.cs
//4.put the settings of the database in appsetting.json
//5.in the terminal==> dotnet ef migrations add InitialCreate
// 6.dotnet ef database update
// if you have add a new column == > dotnet ef migrations add AddNewColumn
// dotnet ef database update
// 
