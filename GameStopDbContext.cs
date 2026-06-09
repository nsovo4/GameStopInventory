using Microsoft.EntityFrameworkCore;
using GameStopInventory.Models;

namespace GameStopInventory
{
    public class GameStopDbContext : DbContext
    {
        public GameStopDbContext(DbContextOptions<GameStopDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define composite primary key for the mapping table
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            // Map C# models directly to existing Azure SQL tables
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<UserRole>().ToTable("UserRoles");
        }
    }
}