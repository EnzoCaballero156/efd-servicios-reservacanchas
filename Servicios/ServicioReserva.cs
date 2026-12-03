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
        // ConvertAll es para convertir todos los datos dentro de una lista
        // en este caso, para ponerlos en el formato del DTO ReservaResponse
        return repositorioReservas.ListarTodos().ConvertAll(r => new ReservaResponse(r)); 
    }

    public ReservaResponse BuscarPorCodigo(string codigo)
    {
        var reserva = repositorioReservas.BuscarPorCodigo(codigo) ?? throw new RecursoNoEncontradoException("No existe una reserva con el código consultado.");
        // new es para crear una instancia de ReservaResponse (el DTO).
        // se pone sin el nombre de la clase porque ya está definida como el tipo de dato que se retornará en este método
        return new(reserva); 
    }

    public ReservaResponse Crear(CrearReservaRequest request, string correo)
    {
        if (repositorioReservas.BuscarPorCodigo(request.Codigo) != null)
        {
            throw new ConflictoException("Ya existe un reserva con el código asignado.");
        }

        // en la parte de cliente, ahora se busca por correo para verificar que el usuario autenticado esté vinculado a un cliente registrado en BD
        var cliente = repositorioClientes.BuscarPorCorreo(correo) ?? throw new RecursoNoEncontradoException("El usuario no está vinculado a ningún cliente.");
        var cancha = repositorioCancha.BuscarPorCodigo(request.CodCancha) ?? throw new RecursoNoEncontradoException("La cancha no existe.");
        
        if (cancha.Estado.Equals("Ocupado")) throw new ConflictoException("La cancha ya se encuentra ocupada.");

        using (IDbContextTransaction transaccion = contexto.Database.BeginTransaction()) // se inicializa la transacción
        {
            cancha.Estado = "Ocupado"; // cambiar el estado de la cancha a Ocupado
            Reserva nuevaReserva = new(request.Codigo, cliente, cancha, request.Fecha, request.HoraInicio, request.Estado, request.Precio);
            repositorioReservas.Agregar(nuevaReserva); // se agrega la nueva reserva a la base de datos
            transaccion.Commit(); // si todo el flujo salió bien, se realiza el commit. caso contrario, se ejecuta un rollback para revertir.

            return new(nuevaReserva); // retornar el objeto de Reserva en formato ReservaResponse.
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
        Reserva reserva = repositorioReservas.BuscarPorCodigo(codigo) ?? // añadido para cambiar el estado de la cancha a libre si su reserva fue eliminada
            throw new RecursoNoEncontradoException("La reserva no existe.");
        reserva.Cancha.Estado = "Libre"; // cambiar de "Ocupado" a "Libre" al estado de la cancha con reserva
        repositorioReservas.Actualizar(reserva); // actualizar los datos, se guarda tanto para la tabla Reservas como para la tabla Canchas
        return repositorioReservas.EliminarPorCodigo(codigo); // eliminar la reserva recién
    }

    public ResultadoPaginado<ReservaResponse> Buscar(FiltroReservas filtro)
    {   
        return repositorioReservas.Buscar(filtro);
    }
}