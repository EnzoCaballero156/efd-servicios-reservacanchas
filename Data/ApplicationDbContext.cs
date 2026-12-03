using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReservaCanchas.Modelos;

namespace ReservaCanchas.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> opciones) 
        : IdentityDbContext<IdentityUser>(opciones)
    {
        public DbSet<Cancha> Canchas => Set<Cancha>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Reserva> Reservas => Set<Reserva>();
    }
}