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

        public Cliente? BuscarPorCorreo(string correo) // añadido para buscar por correo en el token
        {
            return context.Clientes
                .FirstOrDefault(cliente => cliente.Correo == correo); // recordar que FirstOrDefault es: o devuelve el objeto o devuelve null si no lo encuentra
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
            IQueryable<Cliente> consulta = context.Clientes.AsNoTracking(); // crear la consulta sin rastrear cambios en las entidades

            if (string.IsNullOrWhiteSpace(filtro.Codigo) == false) // validar si el codigo no es nulo o no tiene espacios en blanco
            {
                consulta = consulta.Where(c => EF.Functions.Like(c.Codigo, $"%{filtro.Codigo}%")); // buscar según el código ingresado
            }

            if (string.IsNullOrWhiteSpace(filtro.Nombre) == false) // validar lo mismo pero con el nombre
            {
                consulta = consulta.Where(c => EF.Functions.Like(c.Nombre, $"%{filtro.Nombre}%")); // buscar según el nombre ingresado
            }

            if (filtro.Orden == "codigo") // si el orden definido es por código, se ordena por código de forma descendente
            {
                consulta = consulta.OrderByDescending(c => c.Codigo).ThenBy(c => c.Id);
            }
            else // caso contrario, se ordena por nombre
            {
                consulta = consulta.OrderBy(c => c.Nombre).ThenBy(c => c.Id);
            }

            int total = consulta.Count(); // obtener numero total de datos encontrados
            List<Cliente> datos = consulta
                .Skip((filtro.Pagina - 1) * filtro.Tamano) // numero de saltos según página.
                .Take(filtro.Tamano)
                .ToList();

            // Skip ejemplo: pagina = 1, tamaño = 5. 1 - 1 = 0, 0 * 5 = 0. no se saltará ningún dato pues es la primera pagina

            return new ResultadoPaginado<Cliente>(datos, total, filtro.Pagina, filtro.Tamano);
        }
    }
}
