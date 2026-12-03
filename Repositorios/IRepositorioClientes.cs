using ReservaCanchas.Dtos;
using ReservaCanchas.Modelos;

namespace ReservaCanchas.Repositorios
{
    public interface IRepositorioClientes
    {
        List<Cliente> ListarTodos();
        Cliente? BuscarPorCodigo(string codigo);
        Cliente? BuscarPorCorreo(string correo);
        void Agregar(Cliente cliente);
        bool Actualizar(Cliente cliente);
        bool EliminarPorCodigo(string codigo);
        ResultadoPaginado<Cliente> Buscar(FiltroClientes filtro);
    }
}
