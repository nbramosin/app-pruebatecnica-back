namespace app_pruebatecnica_web_back.Aplicacion.DTOs
{
    public class ProductoRequestDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
