using app_pruebatecnica_web_back.Aplicacion.DTOs;
using app_pruebatecnica_web_back.Dominio.Entidades;
using app_pruebatecnica_web_back.Dominio.Interfaces;

namespace app_pruebatecnica_web_back.Aplicacion.Servicios
{
    public class ProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }
        public async Task<int> InsertarProducto(ProductoRequestDTO request)
        {
            if(request.Precio <= 0)
            {
                throw new Exception("El precio debe ser mayor a 0");
            }

            var producto = new Producto
            {
                Nombre = request.Nombre,
                Precio = request.Precio,
                FechaCreacion = request.FechaCreacion,
            };

            return await _productoRepository.Insertar(producto);
        }

        public async Task<List<Producto>> ObtenerProductos()
        {
            return await _productoRepository.ObtenerProductos();
        }

        public async Task<List<Producto>> FiltrarProductoPorCodigoNombre(int codigo, string nombre)
        {
            return await _productoRepository.FiltrarProductoPorCodigoNombre(codigo, nombre);
        }
    }
}
