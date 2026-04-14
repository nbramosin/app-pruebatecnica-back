namespace app_pruebatecnica_web_back.Dominio.Entidades
{
    public class Producto
    {
        public int Id { get; set; }
        //public int Codigo { get; set; }
        public string Nombre { get; set; } = string.Empty;
        //public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
