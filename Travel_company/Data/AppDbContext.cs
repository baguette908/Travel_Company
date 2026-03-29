using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Travel_company.Models;

namespace Travel_company.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Destinations> Destinations { get; set; }

        public DbSet<TravelVouchers> TravelVouchers { get; set; }

        public AppDbContext() {
        
        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=localhost;Database=Travel_company;UID=sa;PWD=19334225Aa;TrustServerCertificate=True"
                );
            }
        }
    }
}
