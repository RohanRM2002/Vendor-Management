using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Dev2.Models;   // IMPORTANT

namespace YourProjectName.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vendor> Vendors { get; set; }
    }
}