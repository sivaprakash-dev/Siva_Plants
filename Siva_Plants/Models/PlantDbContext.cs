using Microsoft.EntityFrameworkCore;

namespace Siva_Plants.Models
{
    public class PlantDbContext : DbContext
    {
        public PlantDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<Plant> Plants { get; set; }
    }
}
