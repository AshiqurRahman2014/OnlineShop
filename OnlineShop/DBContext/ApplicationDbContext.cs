using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;

namespace OnlineShop.DBContext
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<ProductTypes> productTypes { get; set; }
    }
}
