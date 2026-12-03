using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ReservaCanchas.Dtos;
using ReservaCanchas.Servicios;
using ReservaCanchas.Modelos;

namespace ReservaCanchas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ServicioAuth servicio) : ControllerBase
{
    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioResponse>> Registrar(RegistroRequest request)
    {
        UsuarioResponse usuario = await servicio.RegistrarAsync(request);
        return Created("/api/auth/@me", usuario); // devuelve 201 created, con los datos del usuario
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        return Ok(await servicio.LoginAsync(request)); // devuelve el valor del token y su fecha de expiración
    }

    // authorize es para proteger una ruta específica y exigir que se monte el token generado al autenticarse para poder accederla
    [Authorize]
    [HttpGet("@me")] // ruta para recibir datos actuales del usuario autenticado
    public ActionResult<PerfilResponse> Me()
    {
        string id = User.FindFirstValue(ClaimTypes.NameIdentifier)!; // obtener id del user
        string correo = User.FindFirstValue(ClaimTypes.Email)!; // obtener correo del user
        List<string> roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList(); // añadido, para obtener los roles en una lista y mostrarlos en la respuesta JSON
        return Ok(new PerfilResponse(id, correo, roles)); // se devuelve el PerfilResponse añadido
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("grant")]
    public async Task <ActionResult<PerfilResponse>> OtorgarAdmin(OtorgarAdminRequest request)
    {
        return Ok(await servicio.OtorgarAdminAsync(request));
    }
}