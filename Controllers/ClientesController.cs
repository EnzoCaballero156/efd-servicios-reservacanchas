using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservaCanchas.Dtos;
using ReservaCanchas.Modelos;
using ReservaCanchas.Servicios;

namespace ReservaCanchas.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientesController(ServicioCliente servicio) : ControllerBase
{
    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    public ActionResult<List<Cliente>> ListarTodos()
    {
        return Ok(servicio.ListarTodos());
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{codigo}")]
    public ActionResult<Cliente> BuscarPorCodigo(string codigo)
    {
        return Ok(servicio.BuscarPorCodigo(codigo));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{codigo}/detalle")]
    public ActionResult<ClienteDetalleResponse> ObtenerDetalle(string codigo)
    {
        return Ok(servicio.ObtenerDetalle(codigo));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public ActionResult<Cliente> Registrar(CrearClienteRequest request)
    {
        var nuevoCliente = servicio.Crear(request); 
        return Created($"api/clientes/{request.Codigo}", nuevoCliente); 
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPatch("{codigo}")]
    public ActionResult<Cliente> Actualizar(string codigo, ActualizarClienteRequest request)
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
    public ActionResult<ResultadoPaginado<Cliente>> Buscar([FromQuery] FiltroClientes filtro)
    {
        return Ok(servicio.Buscar(filtro));
    }
}
