namespace app_pruebatecnica_web_back.Aplicacion.DTOs
{
    public class APIResponseDTO<T>
    {
        public HeaderDTO? Header { get; set; }
        public T? Body { get; set; }
    }
}
