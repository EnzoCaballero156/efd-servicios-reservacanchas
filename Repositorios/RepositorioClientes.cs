using Microsoft.EntityFrameworkCore;
using ReservaCanchas.Data;
using ReservaCanchas.Modelos;
using ReservaCanchas.Dtos;

namespace ReservaCanchas.Repositorios
{
    public class RepositorioClientes(ApplicationDbContext context) : IRepositorioClientes
    {
        public List<Cliente> ListarTodos()
        {
            return context.Clientes
                .OrderByDescending(cliente => cliente.Nombre)
                .ToList();
        }

        public Cliente? BuscarPorCodigo(string codigo)
        {
            return context.Clientes
                .FirstOrDefault(cliente => cliente.Codigo == codigo);
        }

        public Cliente? BuscarPorCorreo(string correo)
        {
            return context.Clientes
                .FirstOrDefault(cliente => cliente.Correo == correo);
        }

        public void Agregar(Cliente cliente)
        {
            context.Clientes.Add(cliente);
            context.SaveChanges();
        }

        public bool Actualizar(Cliente cliente)
        {
            context.Clientes.Update(cliente);
            var filasAfectadas = context.SaveChanges();
            return filasAfectadas > 0;
        }

        public bool EliminarPorCodigo(string codigo)
        {
            var cliente = context.Clientes
                .FirstOrDefault(cliente => cliente.Codigo == codigo);

            if (cliente == null)
            {
                return false;
            }

            context.Clientes.Remove(cliente);
            var filasAfectadas = context.SaveChanges();
            return filasAfectadas > 0;
        }

        public ResultadoPaginado<Cliente> Buscar(FiltroClientes filtro)
        {
            IQueryable<Cliente> consulta = context.Clientes.AsNoTracking();

            if (string.IsNullOrWhiteSpace(filtro.Codigo) == false) 
            {
                consulta = consulta.Where(c => EF.Functions.Like(c.Codigo, $"%{filtro.Codigo}%"));
            }

            if (string.IsNullOrWhiteSpace(filtro.Nombre) == false)
            {
                consulta = consulta.Where(c => EF.Functions.Like(c.Nombre, $"%{filtro.Nombre}%"));
            }

            if (filtro.Orden == "codigo")
            {
                consulta = consulta.OrderByDescending(c => c.Codigo).ThenBy(c => c.Id);
            }
            else
            {
                consulta = consulta.OrderBy(c => c.Nombre).ThenBy(c => c.Id);
            }

            int total = consulta.Count();
            List<Cliente> datos = consulta
                .Skip((filtro.Pagina - 1) * filtro.Tamano)
                .Take(filtro.Tamano)
                .ToList();

            return new ResultadoPaginado<Cliente>(datos, total, filtro.Pagina, filtro.Tamano);
        }
    }
}
