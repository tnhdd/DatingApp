using DatingApp.Entity;
using Microsoft.EntityFrameworkCore;

namespace DatingApp.Data
{
    public class UserDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Users> Users { get; set; }
    }
}
