using Microsoft.EntityFrameworkCore;
using Stud.Models;

namespace Stud.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Info> Info { get; set; }
    }
}