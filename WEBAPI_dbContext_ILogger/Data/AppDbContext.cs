using Microsoft.EntityFrameworkCore;
using WEBAPI_dbContext_ILogger.Models;

namespace WEBAPI_dbContext_ILogger.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }
    }
}
