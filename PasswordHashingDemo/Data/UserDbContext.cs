using Microsoft.EntityFrameworkCore;
using PasswordHashingDemo.Models;
namespace PasswordHashingDemo.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {}

        public DbSet<User> Users { get; set; }
    }
}