using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservaCanchas.Dtos;
using ReservaCanchas.Modelos;
using ReservaCanchas.Servicios;

namespace ReservaCanchas.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Authorize encima de la clase hace que todas las rutas estén protegidas.
public class CanchasController(ServicioCancha servicio) : ControllerBase
{
    [AllowAnonymous] // AllowAnonymous define una ruta que puede ser accedida sin necesidad de un token
    [HttpGet]
    public ActionResult<List<Cancha>> ListarTodos()
    {
        return Ok(servicio.ListarTodos());
    }

    [AllowAnonymous]
    [HttpGet("{codigo}")]
    public ActionResult<Cancha> BuscarPorCodigo(string codigo)
    {
        return Ok(servicio.BuscarPorCodigo(codigo));
    }

    [Authorize(Roles = Roles.Admin)] // protegido para que solo el admin pueda acceder a las rutas
    [HttpPost] 
    public ActionResult<Cancha> Crear(CrearCanchaRequest request) // solo guiarse del ejm del profe para aplicar DTO
    {
        var nuevaCancha = servicio.Crear(request);
        return Created($"api/canchas/{request.Codigo}", nuevaCancha);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{codigo}")]
    public ActionResult<Cancha> Actualizar(string codigo, ActualizarCanchaRequest request) // solo guiarse del ejm del profe para aplicar DTO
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

    [AllowAnonymous]
    [HttpGet("buscar")]
    public ActionResult<ResultadoPaginado<Cancha>> Buscar([FromQuery] FiltroCanchas filtro)
    {
        return Ok(servicio.Buscar(filtro));
    }
}
