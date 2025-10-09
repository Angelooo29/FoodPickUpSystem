using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace FoodPickUpSystem
{
    // 1️ The database context (connects your app to the database)
    public class AppDbContext : DbContext
    {
        // Example table - replace or add more later
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 2️ Load the connection string from appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    // 3️ Example table class (represents a table in the database)
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }


}
