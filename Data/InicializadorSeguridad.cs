using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.WebEncoders.Testing;
using ReservaCanchas.Modelos;

namespace ReservaCanchas.Data;

// esta clase se llamará dentro del using IserviceScope en Program.cs, para inicializar estas configuraciones
public static class InicializadorSeguridad
{
    public static async Task EjecutarAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        // pedimos manualmente los servicios de gestión de roles y usuarios al contenedor de inyección de dependencias
        RoleManager<IdentityRole> gestorRoles = servicios.GetRequiredService<RoleManager<IdentityRole>>();
        UserManager<IdentityUser> gestorUsuarios = servicios.GetRequiredService<UserManager<IdentityUser>>();

        // se define la lista de roles, usando los atributos de la clase Roles (en modelos)
        List<string> roles = [Roles.Admin, Roles.Cliente];

        foreach (string rol in roles) // por cada rol en la lista, si no existe, se crea (ayuda a evitar duplicados)
        {
            if (await gestorRoles.RoleExistsAsync(rol) == false) await gestorRoles.CreateAsync(new(rol));
            // todos estos registros se insertarán en la tabla "aspnetroles"
        }

        string correoAdmin = configuracion["Admin:Correo"]!; // agarramos el correo creado en user-secrets para el admin
        IdentityUser? admin = await gestorUsuarios.FindByEmailAsync(correoAdmin); // buscamos el usuario administrador por el correo

        if (admin != null) return; // si el usuario administrador ya existe, paramos
        
        // caso contrario, se crea
        admin = new() { UserName = correoAdmin, Email = correoAdmin };
        await gestorUsuarios.CreateAsync(admin, configuracion["Admin:Contrasena"]!); // se crea y se le asigna la contraseña definida en user-secrets
        await gestorUsuarios.AddToRoleAsync(admin, Roles.Admin); // le asignamos el rol de admin y ello inserta una fila en la tabla "aspnetuserroles" (id de usuario e id de rol respectivo)
    }
}