using Microsoft.AspNetCore.Identity;
using ReservaCanchas.Modelos;

namespace ReservaCanchas.Data;

public static class InicializadorSeguridad
{
    public static async Task EjecutarAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        RoleManager<IdentityRole> gestorRoles = servicios.GetRequiredService<RoleManager<IdentityRole>>();
        UserManager<IdentityUser> gestorUsuarios = servicios.GetRequiredService<UserManager<IdentityUser>>();

        List<string> roles = [Roles.Admin, Roles.Cliente];

        foreach (string rol in roles)
        {
            if (await gestorRoles.RoleExistsAsync(rol) == false) await gestorRoles.CreateAsync(new(rol));
        }

        string correoAdmin = configuracion["Admin:Correo"]!;
        IdentityUser? admin = await gestorUsuarios.FindByEmailAsync(correoAdmin);
        if (admin != null) return;
        
        admin = new() { UserName = correoAdmin, Email = correoAdmin };
        await gestorUsuarios.CreateAsync(admin, configuracion["Admin:Contrasena"]!);
        await gestorUsuarios.AddToRoleAsync(admin, Roles.Admin);
    }
}