using Microsoft.EntityFrameworkCore;
using ReservaCanchas.Data;
using ReservaCanchas.Modelos;
using ReservaCanchas.Dtos;
namespace ReservaCanchas.Repositorios
{
    public class RepositorioReservas(ApplicationDbContext context) : IRepositorioReservas
    {
        public List<Reserva> ListarTodos()
        {
            return context.Reservas
                .AsNoTracking() // desactivar rastreo de cambios en entidades
                .Include(r => r.Cliente) // incluir los datos del atributo relacionado Cliente
                .Include(r => r.Cancha) // incluir también datos del atributo relacionado Canchas
                .ToList();
        }

        public Reserva? BuscarPorCodigo(string codigo)
        {
            return context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Cancha)
                .FirstOrDefault(reserva => reserva.Codigo == codigo);
        }

        public void Agregar(Reserva reserva)
        {
            context.Reservas.Add(reserva);
            context.SaveChanges();
        }

        public bool Actualizar(Reserva reserva)
        {
            context.Reservas.Update(reserva);
            var filasAfectadas = context.SaveChanges();
            return filasAfectadas > 0;
        }

        public bool EliminarPorCodigo(string codigo)
        {
            var reserva = context.Reservas
                .FirstOrDefault(reserva => reserva.Codigo == codigo);

            if (reserva == null)
            {
                return false;
            }

            context.Reservas.Remove(reserva);
            var filasAfectadas = context.SaveChanges();
            return filasAfectadas > 0;
        }

        public ResultadoPaginado<ReservaResponse> Buscar(FiltroReservas filtro)
        {
            IQueryable<Reserva> consulta = context.Reservas.AsNoTracking();

            if (string.IsNullOrWhiteSpace(filtro.Codigo) == false)
            {
                consulta = consulta.Where(r => EF.Functions.Like(r.Codigo, $"%{filtro.Codigo}%"));
            }

            if (filtro.Orden == "codigo")
            {
                consulta = consulta.OrderByDescending(r => r.Codigo).ThenBy(r => r.Id);
            }
            else
            {
                consulta = consulta.OrderBy(r => r.Fecha).ThenBy(r => r.HoraInicio).ThenBy(r => r.Id);
            }

            int total = consulta.Count();
            List<ReservaResponse> datos = consulta
                .Include(r => r.Cliente)
                .Include(r => r.Cancha)
                .Skip((filtro.Pagina - 1) * filtro.Tamano)
                .Take(filtro.Tamano)
                .Select(r => new ReservaResponse(r)) // convertir datos a formato ReservaResponse (DTO)
                .ToList();

            return new ResultadoPaginado<ReservaResponse>(datos, total, filtro.Pagina, filtro.Tamano);
        }
    }
}
