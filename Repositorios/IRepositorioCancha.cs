using Microsoft.EntityFrameworkCore;
using ReservaCanchas.Dtos;
using ReservaCanchas.Modelos;

namespace ReservaCanchas.Repositorios
{
    public interface IRepositorioCancha
    {
        List<Cancha> ListarTodos();
        Cancha? BuscarPorCodigo(string codigo);
        void Agregar(Cancha cancha);
        bool Actualizar(Cancha cancha);
        bool EliminarPorCodigo(string codigo);
        ResultadoPaginado<Cancha> Buscar(FiltroCanchas filtro);
    }
}
