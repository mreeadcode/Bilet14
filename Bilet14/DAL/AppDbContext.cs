using Bilet14.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet14.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Chef> Chefs { get; set; }
    }
}
