using SistemaOpiniones.ETL.Services;

namespace SistemaOpiniones.ETL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            var configuration = builder.Configuration;

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión DefaultConnection.");

            var csvPath = configuration["Sources:CsvPath"]
                ?? throw new InvalidOperationException(
                    "No se encontró la ruta Sources:CsvPath.");

            var apiUrl = configuration["Sources:ApiUrl"]
                ?? throw new InvalidOperationException(
                    "No se encontró la URL Sources:ApiUrl.");

            builder.Services.AddHostedService<Worker>();

            builder.Services.AddScoped<IDataExtractor>(_ =>
                new CsvExtractor(csvPath));

            builder.Services.AddScoped<DatabaseExtractor>(_ =>
                new DatabaseExtractor(connectionString));

            builder.Services.AddScoped<ApiExtractor>(_ =>
                new ApiExtractor(apiUrl));

            builder.Services.AddScoped<DataTransformer>();

            builder.Services.AddScoped<DataLoader>(_ =>
                new DataLoader(connectionString));

            var host = builder.Build();

            host.Run();
        }
    }
}