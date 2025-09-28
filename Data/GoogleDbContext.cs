using Microsoft.EntityFrameworkCore;
using Google2FADemo.Models;

namespace Google2FADemo.Data
{
    public class GoogleDbContext : DbContext
    {

        public GoogleDbContext(DbContextOptions<GoogleDbContext> options) 
            : base(options)
        {

        }

        public virtual DbSet<UserModel> Users { get; set; } 
    }
}
