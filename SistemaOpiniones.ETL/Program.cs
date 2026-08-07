using SistemaOpiniones.ETL.Services;

namespace SistemaOpiniones.ETL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            // Configuración
            var configuration = builder.Configuration;

            // Registrar servicios
            builder.Services.AddHostedService<Worker>();

            // Registrar extractores
            builder.Services.AddScoped<IDataExtractor>(provider =>
            {
                var config = provider.GetRequiredService<IConfiguration>();
                var csvPath = config["Sources:CsvPath"];
                return new CsvExtractor(csvPath);
            });

            builder.Services.AddScoped<DatabaseExtractor>();
            builder.Services.AddScoped<ApiExtractor>();
            builder.Services.AddScoped<DataTransformer>();
            builder.Services.AddScoped<DataLoader>();

            var host = builder.Build();
            host.Run();
        }
    }
}