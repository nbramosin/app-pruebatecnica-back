using app_pruebatecnica_web_back.Infraestructura.Data;
using Microsoft.AspNetCore.Mvc;

namespace app_pruebatecnica_web_back.API.Controladores
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("conexion")]
        public IActionResult ProbarConexion()
        {
            try
            {
                var puedeConectar = _context.Database.CanConnect();

                if (puedeConectar)
                    return Ok("Conexión exitosa a la base de datos");

                return BadRequest("No se puede conectar");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}
