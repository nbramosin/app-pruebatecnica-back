using app_pruebatecnica_web_back.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace app_pruebatecnica_web_back.Infraestructura.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
        public DbSet<Producto> Productos { get; set; }

    }
}
