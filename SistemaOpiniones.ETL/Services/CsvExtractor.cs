using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using SistemaOpiniones.ETL.Models;
using System.Globalization;

namespace SistemaOpiniones.ETL.Services
{
    public class CsvExtractor : IDataExtractor
    {
        private readonly string _filePath;

        public CsvExtractor(string filePath)
        {
            _filePath = filePath;
        }

        public async Task<List<Opinion>> ExtractOpinionsAsync()
        {
            var opinions = new List<Opinion>();

            try
            {
                // Crear archivo CSV de ejemplo si no existe
                if (!File.Exists(_filePath))
                {
                    CreateSampleCsv();
                }

                using var reader = new StreamReader(_filePath);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                });

                var records = csv.GetRecords<CsvOpinionRecord>().ToList();

                foreach (var record in records)
                {
                    opinions.Add(new Opinion
                    {
                        IdCliente = record.IdCliente,
                        IdProducto = record.IdProducto,
                        IdFuente = 1, // CSV
                        Fecha = record.Fecha,
                        Comentario = record.Comentario,
                        Clasificacion = "Neutra", // Temporal, se clasificará después
                        PuntajeSatisfaccion = record.PuntajeSatisfaccion,
                        FechaProcesamiento = DateTime.Now
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer CSV: {ex.Message}");
            }

            return opinions;
        }

        private void CreateSampleCsv()
        {
            var lines = new List<string>
            {
                "IdCliente,IdProducto,Fecha,Comentario,PuntajeSatisfaccion",
                "1,1,2025-06-01,Excelente producto,5",
                "2,1,2025-06-02,Muy buen teléfono,4",
                "3,2,2025-06-03,La mejor laptop,5",
                "1,2,2025-06-04,Buena pero cara,3"
            };

            File.WriteAllLines(_filePath, lines);
        }

        // Clase auxiliar para leer CSV
        private class CsvOpinionRecord
        {
            public int IdCliente { get; set; }
            public int IdProducto { get; set; }
            public DateTime Fecha { get; set; }
            public string Comentario { get; set; }
            public int PuntajeSatisfaccion { get; set; }
        }
    }
}