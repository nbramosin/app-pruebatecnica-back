using app_pruebatecnica_web_back.Dominio.Entidades;

namespace app_pruebatecnica_web_back.Aplicacion.DTOs
{
    public class ProductoResponseDTO
    {
        public List<Producto> Producto { get; set; } = new();
    }
}
