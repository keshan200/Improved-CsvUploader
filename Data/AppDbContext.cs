using Microsoft.EntityFrameworkCore;
using CsvUploaderApp.Models;

namespace CsvUploaderApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Person> People => Set<Person>();
    }
}
