using Microsoft.EntityFrameworkCore.Storage;
using ReservaCanchas.Data;
using ReservaCanchas.Dtos;
using ReservaCanchas.Excepciones;
using ReservaCanchas.Modelos;
using ReservaCanchas.Repositorios;

namespace ReservaCanchas.Servicios;

public class ServicioReserva(
    IRepositorioReservas repositorioReservas, 
    IRepositorioCancha repositorioCancha, 
    IRepositorioClientes repositorioClientes,
    ApplicationDbContext contexto
    )
{
    public List<ReservaResponse> ListarTodos()
    {
        return repositorioReservas.ListarTodos().ConvertAll(r => new ReservaResponse(r)); 
    }

    public ReservaResponse BuscarPorCodigo(string codigo)
    {
        var reserva = repositorioReservas.BuscarPorCodigo(codigo) ?? throw new RecursoNoEncontradoException("No existe una reserva con el código consultado.");
        return new(reserva); 
    }

    public ReservaResponse Crear(CrearReservaRequest request, string correo)
    {
        if (repositorioReservas.BuscarPorCodigo(request.Codigo) != null)
        {
            throw new ConflictoException("Ya existe un reserva con el código asignado.");
        }

        var cliente = repositorioClientes.BuscarPorCorreo(correo) ?? throw new RecursoNoEncontradoException("El usuario no está vinculado a ningún cliente.");
        var cancha = repositorioCancha.BuscarPorCodigo(request.CodCancha) ?? throw new RecursoNoEncontradoException("La cancha no existe.");
        
        if (cancha.Estado.Equals("Ocupado")) throw new ConflictoException("La cancha ya se encuentra ocupada.");

        using (IDbContextTransaction transaccion = contexto.Database.BeginTransaction())
        {
            cancha.Estado = "Ocupado";
            Reserva nuevaReserva = new(request.Codigo, cliente, cancha, request.Fecha, request.HoraInicio, request.Estado, request.Precio);
            repositorioReservas.Agregar(nuevaReserva);
            transaccion.Commit();

            return new(nuevaReserva);
        }
    }

    public ReservaResponse Actualizar(string codigo, ActualizarReservaRequest request)
    {
        var reserva = repositorioReservas.BuscarPorCodigo(codigo) ?? 
            throw new RecursoNoEncontradoException("No existe una reserva con el código asignado.");
        reserva.Estado = request.Estado;
        repositorioReservas.Actualizar(reserva);

        return new(reserva);
    }

    public bool Eliminar(string codigo)
    {
        Reserva reserva = repositorioReservas.BuscarPorCodigo(codigo) ??
            throw new RecursoNoEncontradoException("La reserva no existe.");
        reserva.Cancha.Estado = "Libre";
        repositorioReservas.Actualizar(reserva);
        return repositorioReservas.EliminarPorCodigo(codigo);
    }

    public ResultadoPaginado<ReservaResponse> Buscar(FiltroReservas filtro)
    {   
        return repositorioReservas.Buscar(filtro);
    }
}