using Microsoft.EntityFrameworkCore;
using first_mvc_web_app.Models;

namespace first_mvc_web_app.Data
{
    //Primary Constructor
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        // General Constructor
        //public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        //{

        //}

        //Tables
        public DbSet<UserModel> Users { get; set; }
        public DbSet<ProductModel> Products { get; set; }

    }
}
