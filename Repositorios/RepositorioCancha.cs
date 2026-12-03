using Microsoft.EntityFrameworkCore;
using ReservaCanchas.Data;
using ReservaCanchas.Modelos;
using ReservaCanchas.Dtos;

namespace ReservaCanchas.Repositorios
{
    public class RepositorioCancha(ApplicationDbContext context) : IRepositorioCancha
    {

        public List<Cancha> ListarTodos()
        {
            return context.Canchas.ToList();
        }

        public Cancha? BuscarPorCodigo(string codigo)
        {
            return context.Canchas
                .FirstOrDefault(cancha => cancha.Codigo == codigo);
        }

        public void Agregar(Cancha cancha)
        {
            context.Canchas.Add(cancha);
            context.SaveChanges();
        }

        public bool Actualizar(Cancha cancha)
        {
            context.Canchas.Update(cancha);
            var filasAfectadas = context.SaveChanges();

            return filasAfectadas > 0;
        }

        public bool EliminarPorCodigo(string codigo)
        {
            var cancha = context.Canchas
                .FirstOrDefault(cancha => cancha.Codigo == codigo);

            if (cancha == null)
            {
                return false;
            }

            context.Canchas.Remove(cancha);
            var filasAfectadas = context.SaveChanges();
            return filasAfectadas > 0;
        }

        public ResultadoPaginado<Cancha> Buscar(FiltroCanchas filtro)
        {
            IQueryable<Cancha> consulta = context.Canchas.AsNoTracking();

            if (string.IsNullOrWhiteSpace(filtro.Nombre) == false)
            {
                consulta = consulta.Where(e => EF.Functions.Like(e.Nombre, $"%{filtro.Nombre}%"));
            }

            if (string.IsNullOrWhiteSpace(filtro.Codigo) == false)
            {
                consulta = consulta.Where(e => EF.Functions.Like(e.Codigo, $"%{filtro.Codigo}%"));
            }

            if (filtro.Orden == "codigo")
            {
                consulta = consulta.OrderByDescending(e => e.Codigo).ThenBy(e => e.Id);
            }
            else
            {
                consulta = consulta.OrderBy(e => e.Nombre).ThenBy(e => e.Id);
            }

            var total = consulta.Count();
            var canchas = consulta
                .Skip((filtro.Pagina - 1) * filtro.Tamano)
                .Take(filtro.Tamano)
                .ToList();

            return new ResultadoPaginado<Cancha>(canchas, total, filtro.Pagina, filtro.Tamano);
        }
    }
}
