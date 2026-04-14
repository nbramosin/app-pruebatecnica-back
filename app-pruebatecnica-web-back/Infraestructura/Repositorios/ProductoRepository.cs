using app_pruebatecnica_web_back.Dominio.Entidades;
using app_pruebatecnica_web_back.Dominio.Interfaces;
using app_pruebatecnica_web_back.Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace app_pruebatecnica_web_back.Infraestructura.Repositorios
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Insertar(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();

            return producto.Id; //Devolvemos el Id del Producto
        }

        public async Task<List<Producto>> ObtenerProductos()
        {
            return await _context.Productos
                .OrderBy(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<List<Producto>> FiltrarProductoPorCodigoNombre(int codigo, string nombre)
        {
            var query = _context.Productos.AsQueryable();

            if(codigo != 0)
                query = query.Where(p => p.Id == codigo);

            if (!string.IsNullOrEmpty(nombre))
                query = query.Where(p => p.Nombre.Contains(nombre));

            return await query
                .OrderBy(p => p.FechaCreacion)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
