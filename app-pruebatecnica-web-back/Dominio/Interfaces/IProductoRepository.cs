using app_pruebatecnica_web_back.Dominio.Entidades;

namespace app_pruebatecnica_web_back.Dominio.Interfaces
{
    public interface IProductoRepository
    {
        Task<int> Insertar(Producto producto);
        Task<List<Producto>> ObtenerProductos();
        Task<List<Producto>> FiltrarProductoPorCodigoNombre(int codigo, string nombre);
    }
}
