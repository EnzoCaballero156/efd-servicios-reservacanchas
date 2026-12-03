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
        return Created("/api/auth/@me", usuario);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        return Ok(await servicio.LoginAsync(request));
    }

    [Authorize]
    [HttpGet("@me")]
    public ActionResult<PerfilResponse> Me()
    {
        string id = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        string correo = User.FindFirstValue(ClaimTypes.Email)!;
        List<string> roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        return Ok(new PerfilResponse(id, correo, roles));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("grant")]
    public async Task <ActionResult<PerfilResponse>> OtorgarAdmin(OtorgarAdminRequest request)
    {
        return Ok(await servicio.OtorgarAdminAsync(request));
    }
}