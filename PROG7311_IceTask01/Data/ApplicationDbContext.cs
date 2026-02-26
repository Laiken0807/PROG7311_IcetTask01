using Microsoft.EntityFrameworkCore;
using PROG7311_IceTask01.Models;

namespace PROG7311_IceTask01.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
    }
}