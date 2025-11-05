using LAMAApp.Shared;
using Microsoft.EntityFrameworkCore;

namespace LAMAApp.Server.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Miembro> Miembros { get; set; }
    }

}
