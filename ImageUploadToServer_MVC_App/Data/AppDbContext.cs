using ImageUploadToServer_MVC_App.Models;
using Microsoft.EntityFrameworkCore;

namespace ImageUploadToServer_MVC_App.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Student>Students { get; set; }
    }
}
