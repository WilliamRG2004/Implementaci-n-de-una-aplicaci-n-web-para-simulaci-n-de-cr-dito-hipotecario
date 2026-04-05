using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CreditoMiVivienda.Web.Models;

namespace CreditoMiVivienda.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Propiedad> Propiedades { get; set; } = null!;
        public DbSet<SimulacionCredito> SimulacionesCredito { get; set; } = null!;  // 👈 NUEVO

    }
}
