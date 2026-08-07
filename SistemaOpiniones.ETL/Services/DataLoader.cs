using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using SistemaOpiniones.ETL.Models;

namespace SistemaOpiniones.ETL.Services
{
    public class DataLoader
    {
        private readonly string _connectionString;

        public DataLoader(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task CargarOpinionesAsync(List<Opinion> opiniones)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            foreach (var opinion in opiniones)
            {
                try
                {
                    var query = @"
                        INSERT INTO Opiniones 
                        (IdCliente, IdProducto, IdFuente, Fecha, Comentario, 
                         Clasificacion, PuntajeSatisfaccion, ComentarioLimpio, FechaProcesamiento)
                        VALUES 
                        (@IdCliente, @IdProducto, @IdFuente, @Fecha, @Comentario,
                         @Clasificacion, @PuntajeSatisfaccion, @ComentarioLimpio, @FechaProcesamiento)";

                    using var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@IdCliente", opinion.IdCliente);
                    command.Parameters.AddWithValue("@IdProducto", opinion.IdProducto);
                    command.Parameters.AddWithValue("@IdFuente", opinion.IdFuente);
                    command.Parameters.AddWithValue(
                        "@Fecha",
                        opinion.Fecha < new DateTime(1753, 1, 1)
                            ? DateTime.Now
                            : opinion.Fecha
                    );
                    command.Parameters.AddWithValue("@Comentario", opinion.Comentario ?? "");
                    command.Parameters.AddWithValue("@Clasificacion", opinion.Clasificacion);
                    command.Parameters.AddWithValue("@PuntajeSatisfaccion", opinion.PuntajeSatisfaccion);
                    command.Parameters.AddWithValue("@ComentarioLimpio", opinion.ComentarioLimpio ?? "");
                    command.Parameters.AddWithValue("@FechaProcesamiento", opinion.FechaProcesamiento);

                    await command.ExecuteNonQueryAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al cargar opinión: {ex.Message}");
                }
            }

            await ActualizarMetricasAsync(connection);
        }

        private async Task ActualizarMetricasAsync(SqlConnection connection)
        {
            try
            {
                var query = @"
            MERGE MetricasDiarias AS destino
            USING
            (
                SELECT
                    CAST(Fecha AS DATE) AS Fecha,
                    IdProducto,
                    COUNT(*) AS TotalOpiniones,
                    SUM(CASE WHEN Clasificacion = 'Positiva' THEN 1 ELSE 0 END) AS Positivas,
                    SUM(CASE WHEN Clasificacion = 'Negativa' THEN 1 ELSE 0 END) AS Negativas,
                    SUM(CASE WHEN Clasificacion = 'Neutra' THEN 1 ELSE 0 END) AS Neutras,
                    AVG(CAST(PuntajeSatisfaccion AS DECIMAL(10,2))) AS PromedioSatisfaccion
                FROM Opiniones
                WHERE Fecha >= DATEADD(day, -1, GETDATE())
                GROUP BY CAST(Fecha AS DATE), IdProducto
            ) AS origen
            ON destino.Fecha = origen.Fecha
               AND destino.IdProducto = origen.IdProducto

            WHEN MATCHED THEN
                UPDATE SET
                    TotalOpiniones = origen.TotalOpiniones,
                    Positivas = origen.Positivas,
                    Negativas = origen.Negativas,
                    Neutras = origen.Neutras,
                    PromedioSatisfaccion = origen.PromedioSatisfaccion

            WHEN NOT MATCHED THEN
                INSERT
                (
                    Fecha,
                    IdProducto,
                    TotalOpiniones,
                    Positivas,
                    Negativas,
                    Neutras,
                    PromedioSatisfaccion
                )
                VALUES
                (
                    origen.Fecha,
                    origen.IdProducto,
                    origen.TotalOpiniones,
                    origen.Positivas,
                    origen.Negativas,
                    origen.Neutras,
                    origen.PromedioSatisfaccion
                );";

                using var command = new SqlCommand(query, connection);

                await command.ExecuteNonQueryAsync();

                Console.WriteLine("Métricas diarias actualizadas correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar métricas: {ex.Message}");
            }
        }
    }
}