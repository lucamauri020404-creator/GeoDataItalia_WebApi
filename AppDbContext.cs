using Microsoft.EntityFrameworkCore;
using GeoDataApiItalia.Models;

namespace GeoDataApiItalia
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Comune> Comuni { get; set; }
    }
}
