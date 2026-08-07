using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SistemaOpiniones.ETL.Models;

namespace SistemaOpiniones.ETL.Services
{
    public class DatabaseExtractor : IDataExtractor
    {
        private readonly string _connectionString;

        public DatabaseExtractor(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Opinion>> ExtractOpinionsAsync()
        {
            var opinions = new List<Opinion>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                // Simular extracción de reseñas web
                var query = @"
                    SELECT TOP 10 
                        1 as IdCliente,
                        IdProducto,
                        GETDATE() as Fecha,
                        'Reseña desde la web' as Comentario,
                        4 as PuntajeSatisfaccion
                    FROM Productos";

                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    opinions.Add(new Opinion
                    {
                        IdCliente = reader.GetInt32(0),
                        IdProducto = reader.GetInt32(1),
                        IdFuente = 2, // Web
                        Fecha = reader.GetDateTime(2),
                        Comentario = reader.GetString(3),
                        Clasificacion = "Neutra",
                        PuntajeSatisfaccion = reader.GetInt32(4),
                        FechaProcesamiento = DateTime.Now
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al extraer de BD: {ex.Message}");
            }

            return opinions;
        }
    }
}