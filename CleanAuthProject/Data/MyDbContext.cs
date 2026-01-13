using CleanAuthProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanAuthProject.Data
{
    public class MyDbContext:DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext>options):base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
