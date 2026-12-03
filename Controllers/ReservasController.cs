using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservaCanchas.Dtos;
using ReservaCanchas.Modelos;
using ReservaCanchas.Servicios;

namespace ReservaCanchas.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservasController(ServicioReserva servicio) : ControllerBase
{
    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    public ActionResult<List<ReservaResponse>> ListarTodos()
    {
        return Ok(servicio.ListarTodos());
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{codigo}")]
    public ActionResult<ReservaResponse> BuscarPorCodigo(string codigo)
    {
        return Ok(servicio.BuscarPorCodigo(codigo));
    }

    [Authorize(Roles = Roles.Cliente)] // solo el cliente puede reservar
    [HttpPost]
    public ActionResult<ReservaResponse> Registrar(CrearReservaRequest request)
    {
        string correo = User.FindFirstValue(ClaimTypes.Email)!; // añadido, sacamos el correo del token
        var nuevaReserva = servicio.Crear(request, correo); // nuevo parámetro de correo
        return Created($"api/reservas/{request.Codigo}", nuevaReserva);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{codigo}")]
    public ActionResult<ReservaResponse> Actualizar(string codigo, ActualizarReservaRequest request)
    {
        return Ok(servicio.Actualizar(codigo, request));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{codigo}")]
    public IActionResult Eliminar(string codigo)
    {
        servicio.Eliminar(codigo);
        return NoContent();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("buscar")]
    public ActionResult<ResultadoPaginado<ReservaResponse>> Buscar([FromQuery] FiltroReservas filtro)
    {
        return Ok(servicio.Buscar(filtro));
    }
}
