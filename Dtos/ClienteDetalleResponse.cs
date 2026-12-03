using ReservaCanchas.Modelos;

namespace ReservaCanchas.Dtos;

public class ClienteDetalleResponse
{
    public string Codigo { get; }
    public string Dni { get; }
    public string Nombre { get; }
    public string Apellido { get; }
    public string Telefono { get; }

    public ClienteDetalleResponse(Cliente cliente)
    {
        Codigo = cliente.Codigo;
        Dni = cliente.Dni;
        Nombre = cliente.Nombre;
        Apellido = cliente.Apellido;
        Telefono = cliente.Telefono;
    }
}
