using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EcommerceCristiano.Infrastructure.Persistence
{
    public class EcommerceCristianoDbContextFactory : IDesignTimeDbContextFactory<EcommerceCristianoDbContext>
    {
        public EcommerceCristianoDbContext CreateDbContext(string[] args)
        {
            // 🔹 Construir la configuración leyendo appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // Directorio donde se ejecuta
                .AddJsonFile("appsettings.json")              // Lee appsettings.json
                .Build();

            // 🔹 Obtener la cadena de conexión
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<EcommerceCristianoDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new EcommerceCristianoDbContext(optionsBuilder.Options);
        }
    }
}
