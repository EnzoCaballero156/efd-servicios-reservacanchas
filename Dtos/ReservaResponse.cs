using ReservaCanchas.Modelos;

namespace ReservaCanchas.Dtos;

public class ReservaResponse
{
    public int Id { get; }
    public string Codigo { get; }
    public string CodCliente { get; }
    public string Cliente { get; }
    public string CodCancha { get; }
    public string Cancha { get; }
    public string TipoCancha { get; }

    public DateTime Fecha { get; }
    public TimeSpan HoraInicio { get; }
    public string Estado { get; }
    public decimal Precio { get; }

    public ReservaResponse(Reserva reserva)
    {
        Id = reserva.Id;
        Codigo = reserva.Codigo;
        CodCliente = reserva.Cliente.Codigo;
        Cliente = $"{reserva.Cliente.Nombre} {reserva.Cliente.Apellido}"; // unir el nombre y el apellido del cliente en una sola cadena
        CodCancha = reserva.Cancha.Codigo;
        Cancha = reserva.Cancha.Nombre;
        TipoCancha = reserva.Cancha.Tipo;
        Fecha = reserva.Fecha;
        HoraInicio = reserva.HoraInicio;
        Estado = reserva.Estado;
        Precio = Math.Round(reserva.Precio, 2); // redondear a 2 decimales
    }
}
