using Microsoft.AspNetCore.Identity;
using ReservaCanchas.Dtos;
using ReservaCanchas.Excepciones;
using ReservaCanchas.Modelos;
namespace ReservaCanchas.Servicios;

public class ServicioAuth(UserManager<IdentityUser> gestorUsuarios, ServicioToken servicioToken)
{
    public async Task<UsuarioResponse> RegistrarAsync(RegistroRequest request)
    {
        IdentityUser? existente = await gestorUsuarios.FindByEmailAsync(request.Correo);
        if (existente != null) throw new ConflictoException("Ya existe un usuario con ese correo");

        IdentityUser usuario = new() { UserName = request.Correo, Email = request.Correo };
        IdentityResult resultado = await gestorUsuarios.CreateAsync(usuario, request.Contrasena);
        
        if (!resultado.Succeeded)
        {
            string errores = string.Join(" ", resultado.Errors.Select(e => e.Description));
            throw new ArgumentException(errores);
        }

        await gestorUsuarios.AddToRoleAsync(usuario, Roles.Cliente);
        return new(usuario.Id, usuario.Email!);
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request)
    {
        IdentityUser? usuario = await gestorUsuarios.FindByEmailAsync(request.Correo) ?? throw new CredencialesInvalidasException();

        bool claveCorrecta = await gestorUsuarios.CheckPasswordAsync(usuario, request.Contrasena);
        if (!claveCorrecta) throw new CredencialesInvalidasException();

        IList<string> roles = await gestorUsuarios.GetRolesAsync(usuario);
        return servicioToken.Generar(usuario, roles);
    }

    public async Task<PerfilResponse> OtorgarAdminAsync(OtorgarAdminRequest request)
    {
        IdentityUser? usuario = await gestorUsuarios.FindByEmailAsync(request.Correo)
            ?? throw new RecursoNoEncontradoException($"No existe el usuario con el siguiente correo: {request.Correo}");

        if (await gestorUsuarios.IsInRoleAsync(usuario, Roles.Admin)) throw new ConflictoException($"El usuario ya tiene privilegios de Admin.");
        await gestorUsuarios.AddToRoleAsync(usuario, Roles.Admin);
        IList<string> roles = await gestorUsuarios.GetRolesAsync(usuario);
        return new(usuario.Id, usuario.Email!, roles.ToList());
    }
}