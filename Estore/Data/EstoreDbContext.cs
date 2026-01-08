using Estore.Models;
using Microsoft.EntityFrameworkCore;

namespace Estore.Data
{
    public class EstoreDbContext : DbContext
    {
        public EstoreDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
    }
}
