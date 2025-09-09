using Microsoft.EntityFrameworkCore;
using PasswordMangerApi.Models;

namespace PasswordMangerApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public DbSet<MasterUser> MasterUsers { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    }

}
