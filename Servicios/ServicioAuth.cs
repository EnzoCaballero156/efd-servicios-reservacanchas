using Microsoft.AspNetCore.Identity;
using ReservaCanchas.Dtos;
using ReservaCanchas.Excepciones;
using ReservaCanchas.Modelos;
namespace ReservaCanchas.Servicios;

// UserManager es un gestor de usuarios de Identity. ServicioToken brinda el método para generar un token.
public class ServicioAuth(UserManager<IdentityUser> gestorUsuarios, ServicioToken servicioToken)
{
    public async Task<UsuarioResponse> RegistrarAsync(RegistroRequest request)
    {
        IdentityUser? existente = await gestorUsuarios.FindByEmailAsync(request.Correo); // buscar cuenta por correo para validar existencia
        if (existente != null) throw new ConflictoException("Ya existe un usuario con ese correo"); // si existe bota error

        // caso contrario, continua el flujo creando un nuevo usuario
        IdentityUser usuario = new() { UserName = request.Correo, Email = request.Correo };

        // valida contraseña y la hashea, posteriormente se guarda el usuario
        IdentityResult resultado = await gestorUsuarios.CreateAsync(usuario, request.Contrasena);
        
        if (!resultado.Succeeded)
        {
            // si no funcionó, bota un error.
            string errores = string.Join(" ", resultado.Errors.Select(e => e.Description));
            throw new ArgumentException(errores);
        }

        await gestorUsuarios.AddToRoleAsync(usuario, Roles.Cliente); // añadido, cada nuevo usuario registrado tendrá el rol Cliente definido en Roles
        return new(usuario.Id, usuario.Email!);
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request)
    {
        // busca usuario por email y valida si existe
        IdentityUser? usuario = await gestorUsuarios.FindByEmailAsync(request.Correo) ?? throw new CredencialesInvalidasException();

        // verifica que la contraseña coincida, sino esto devuelve false y se bota un error
        bool claveCorrecta = await gestorUsuarios.CheckPasswordAsync(usuario, request.Contrasena);
        if (!claveCorrecta) throw new CredencialesInvalidasException();

        // usamos el ServicioToken para generar en base al usuario autenticado
        IList<string> roles = await gestorUsuarios.GetRolesAsync(usuario); // añadido, para obtener los roles del usuario antes de generar el token
        return servicioToken.Generar(usuario, roles); // nuevo parámetro de roles
    }

    public async Task<PerfilResponse> OtorgarAdminAsync(OtorgarAdminRequest request) // añadido, para otorgar el rol Admin a un cliente
    {
        IdentityUser? usuario = await gestorUsuarios.FindByEmailAsync(request.Correo) // se busca el usuario por correo. si no existe, se bota error 404.
            ?? throw new RecursoNoEncontradoException($"No existe el usuario con el siguiente correo: {request.Correo}");

        // si el usuario ya tiene el rol Admin, se bota error 409 Conflict, para evitar duplicar el rol.
        if (await gestorUsuarios.IsInRoleAsync(usuario, Roles.Admin)) throw new ConflictoException($"El usuario ya tiene privilegios de Admin.");
        await gestorUsuarios.AddToRoleAsync(usuario, Roles.Admin); // caso contrario, se asigna el rol Admin al usuario elegido 
        IList<string> roles = await gestorUsuarios.GetRolesAsync(usuario); // se obtiene la lista de roles para devolverlo en una respuesta JSON
        return new(usuario.Id, usuario.Email!, roles.ToList());
    }
}