using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReservaCanchas.Modelos;

namespace ReservaCanchas.Data
{
    // esta clase ya no hereda de DbContext, sino ahora de IdentityDbContext para
    // lograr la creación automática de nuevas tablas sobre usuarios y roles
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> opciones) 
        : IdentityDbContext<IdentityUser>(opciones) // reemplaza a DbContext
    {
        // IdentityUser es una nueva clase que contiene atributos como UserName, Email, PasswordHash (nombre de usuario, correo y contraseña hasheada respectivamente)
        public DbSet<Cancha> Canchas => Set<Cancha>(); // Set es un conjunto de datos que no incluye duplicados.
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Reserva> Reservas => Set<Reserva>();
    }
}