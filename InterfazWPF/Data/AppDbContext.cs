using Microsoft.EntityFrameworkCore;
using InterfazWPF.Models;

namespace InterfazWPF.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Cambia el nombre "MVVC_DB" si quieres
            optionsBuilder.UseSqlServer("Server=.;Database=MVVC_DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
