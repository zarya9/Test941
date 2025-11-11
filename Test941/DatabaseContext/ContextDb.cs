using Microsoft.EntityFrameworkCore;
using Test941.Model;

namespace Test941.DatabaseContext
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions options) : base(options) 
        { 
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Login> Logins { get; set; }
    }
}
