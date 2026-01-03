using Microsoft.EntityFrameworkCore;
using StorageSysten.Models;

namespace StorageSysten.Contexts
{
    public class PostgresContext : DbContext
    {
        public DbSet<User> users { get; set; } = null!;
        public DbSet<Product> products { get; set; } = null!;
        public DbSet<Storage> storages { get; set; } = null!;

        public PostgresContext()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=usersdb;Username=postgres;Password=mysecretpassword");
        }
    }
}
