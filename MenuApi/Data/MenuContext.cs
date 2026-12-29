using MenuApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace MenuApi.Data
{
    public class MenuContext : DbContext
    {
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        public MenuContext(DbContextOptions<MenuContext> options) : base(options)
        {
        }
    }
}
