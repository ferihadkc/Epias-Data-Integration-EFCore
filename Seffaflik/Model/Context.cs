using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Seffaflik.Model;
using Microsoft.EntityFrameworkCore;

namespace Seffaflik.Model
{
   
    public class SeffaflikDbContext : DbContext
    {
        public DbSet<AdapterDTO> Seffaflik { get; set; }
    
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=Seffaflik;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}