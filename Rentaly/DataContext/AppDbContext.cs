using Microsoft.EntityFrameworkCore;
using Rentaly.DataContext.Entities;

namespace Rentaly.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Car> Cars { get; set; }
    }
}
