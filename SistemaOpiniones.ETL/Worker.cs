using SistemaOpiniones.ETL.Models;
using SistemaOpiniones.ETL.Services;
using System.Collections.Generic;

namespace SistemaOpiniones.ETL
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("🚀 Iniciando proceso ETL...");

                try
                {
                    using var scope = _serviceProvider.CreateScope();

                    // 1. EXTRACCIÓN
                    _logger.LogInformation("📥 Extrayendo datos...");

                    var csvExtractor = scope.ServiceProvider.GetRequiredService<IDataExtractor>();
                    var csvOpinions = await csvExtractor.ExtractOpinionsAsync();

                    var dbExtractor = scope.ServiceProvider.GetRequiredService<DatabaseExtractor>();
                    var dbOpinions = await dbExtractor.ExtractOpinionsAsync();

                    var apiExtractor = scope.ServiceProvider.GetRequiredService<ApiExtractor>();
                    var apiOpinions = await apiExtractor.ExtractOpinionsAsync();

                    // Combinar todas las opiniones
                    var allOpinions = new List<Opinion>();
                    allOpinions.AddRange(csvOpinions);
                    allOpinions.AddRange(dbOpinions);
                    allOpinions.AddRange(apiOpinions);

                    _logger.LogInformation($"📊 Total de opiniones extraídas: {allOpinions.Count}");

                    // 2. TRANSFORMACIÓN
                    _logger.LogInformation("🔄 Transformando datos...");
                    var transformer = scope.ServiceProvider.GetRequiredService<DataTransformer>();
                    var transformedOpinions = transformer.TransformarOpiniones(allOpinions);

                    _logger.LogInformation($"✅ Opiniones transformadas: {transformedOpinions.Count}");

                    // 3. CARGA
                    _logger.LogInformation("💾 Cargando datos...");
                    var connectionString = _configuration.GetConnectionString("DefaultConnection");
                    var loader = new DataLoader(connectionString);
                    await loader.CargarOpinionesAsync(transformedOpinions);

                    _logger.LogInformation("✅ Proceso ETL completado exitosamente!");

                    // Mostrar resumen
                    MostrarResumen(transformedOpinions);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"❌ Error en el proceso ETL: {ex.Message}");
                }

                // Esperar 5 minutos antes de la próxima ejecución
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        private void MostrarResumen(List<Opinion> opiniones)
        {
            var total = opiniones.Count;
            var positivas = opiniones.Count(o => o.Clasificacion == "Positiva");
            var negativas = opiniones.Count(o => o.Clasificacion == "Negativa");
            var neutras = opiniones.Count(o => o.Clasificacion == "Neutra");

            Console.WriteLine("\n📊 RESUMEN DE OPINIONES:");
            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"✅ Positivas: {positivas} ({positivas * 100 / total}%)");
            Console.WriteLine($"❌ Negativas: {negativas} ({negativas * 100 / total}%)");
            Console.WriteLine($"⚪ Neutras: {neutras} ({neutras * 100 / total}%)");
            Console.WriteLine($"⭐ Puntaje promedio: {opiniones.Average(o => o.PuntajeSatisfaccion):F2}");
        }
    }
}