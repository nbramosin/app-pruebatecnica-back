using app_pruebatecnica_web_back.Aplicacion.DTOs;
using app_pruebatecnica_web_back.Aplicacion.Servicios;
using app_pruebatecnica_web_back.Dominio.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace app_pruebatecnica_web_back.API.Controladores
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _productoService;

        public ProductoController(ProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpPost("producto")]
        public async Task<ActionResult> RegistrarProducto([FromBody] ProductoRequestDTO request)
        {
            var resultado = new APIResponseDTO<object>();
            try
            {
                var idProd = await _productoService.InsertarProducto(request);

                if(idProd == 0)
                {
                    return BadRequest(new APIResponseDTO<object>
                    {
                        Header = new HeaderDTO
                        {
                            CodigoRetorno = 1,
                            DescRetorno = "Producto no registrado"
                        }
                    });
                }

                return CreatedAtAction(nameof(RegistrarProducto), new { idProd }, new APIResponseDTO<object>
                {
                    Header = new HeaderDTO
                    {
                        CodigoRetorno = 0,
                        DescRetorno = "Producto registrado correctamente"
                    },
                    Body = new { Id = idProd }
                });
                
            }
            catch(Exception)
            {
                return StatusCode(500, new APIResponseDTO<object>
                {
                    Header = new HeaderDTO
                    {
                        CodigoRetorno = -1,
                        DescRetorno = "Error interno del servidor"
                    }
                });
            }
        }

        [HttpGet("productos")]
        public async Task<ActionResult> ListarProductos()
        {
            var productos = await _productoService.ObtenerProductos();

            bool existenDatos = productos == null || !productos.Any();

            var resultado = new APIResponseDTO<ProductoResponseDTO>
            {
                Header = new HeaderDTO
                {
                    CodigoRetorno = existenDatos ? 1 : 0,
                    DescRetorno = existenDatos ? "No se encontraron productos" : "OK"
                },

                Body = new ProductoResponseDTO
                {
                    Producto = productos!
                }
            };

            return Ok(resultado);
        }

        [HttpGet("buscar")]
        public async Task<ActionResult> BuscarProductoPorCodigoNombre([FromQuery] int codigo, [FromQuery] string nombre)
        {
            var productoFiltrado = await _productoService.FiltrarProductoPorCodigoNombre(codigo, nombre);

            bool existenDatos = productoFiltrado == null || !productoFiltrado.Any();

            var resultado = new APIResponseDTO<ProductoResponseDTO>
            {
                Header = new HeaderDTO
                {
                    CodigoRetorno = existenDatos ? 1 : 0,
                    DescRetorno = existenDatos ? "No se encontraron productos" : "OK"
                },

                Body = new ProductoResponseDTO
                {
                    Producto = productoFiltrado!
                }
            };

            return Ok(resultado);
        }
    }
}
