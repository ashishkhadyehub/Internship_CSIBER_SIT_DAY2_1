using dotnetCore.Training.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnetCore.Training.Data
{
    //database
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }

        //tables
        public DbSet<Student> Students { get; set; }

    }
}
