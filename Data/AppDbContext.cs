using Microsoft.EntityFrameworkCore;
using WebAPIDemo.Entities;

namespace WebAPIDemo.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = "11111111-1111-1111-1111-111111111111",
                    Name = "Jolly Patel",
                    Email = "jolly@gmail.com",
                    Age = 27
                },
                new User
                {
                    Id = "11111111-1111-1111-1111-111111111112",
                    Name = "Dhwani Patel",
                    Email = "dhwani@gmail.com",
                    Age = 25
                }
            );
        }
    }
}
