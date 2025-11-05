using CourseProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseProject.AppDbContext
{
    public class AppDb : DbContext
    {
        public DbSet<Ingredients> Ingredients { get; set; }
        public DbSet<Recipies> Recipes { get; set; }

        public AppDb(DbContextOptions<AppDb> options) : base(options)
        {
                
        }
    }
}
