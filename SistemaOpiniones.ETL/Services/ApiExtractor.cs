using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SistemaOpiniones.ETL.Models;

namespace SistemaOpiniones.ETL.Services
{
    public class ApiExtractor : IDataExtractor
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public ApiExtractor(string apiUrl)
        {
            _httpClient = new HttpClient();
            _apiUrl = apiUrl;
        }

        public async Task<List<Opinion>> ExtractOpinionsAsync()
        {
            var opinions = new List<Opinion>();

            try
            {
                // Simular llamada a API (en realidad usarías una URL real)
                var response = await _httpClient.GetStringAsync(_apiUrl);
                var apiComments = JsonConvert.DeserializeObject<List<ApiComment>>(response) ?? new List<ApiComment>();

                foreach (var comment in apiComments)
                {
                    opinions.Add(new Opinion
                    {
                        IdCliente = comment.UserId,
                        IdProducto = comment.ProductId,
                        IdFuente = 3, // Red Social
                        Fecha = comment.CreatedAt,
                        Comentario = comment.Text,
                        Clasificacion = "Neutra",
                        PuntajeSatisfaccion = comment.Rating,
                        FechaProcesamiento = DateTime.Now
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al consumir API: {ex.Message}");
                // Si la API no está disponible, usamos datos de ejemplo
                opinions = GetMockApiData();
            }

            return opinions;
        }

        private List<Opinion> GetMockApiData()
        {
            var mockData = new List<Opinion>();
            var random = new Random();

            for (int i = 1; i <= 3; i++)
            {
                mockData.Add(new Opinion
                {
                    IdCliente = i,
                    IdProducto = random.Next(1, 4),
                    IdFuente = 3,
                    Fecha = DateTime.Now.AddDays(-i),
                    Comentario = i % 2 == 0 ? "Excelente producto" : "No me gustó mucho",
                    Clasificacion = "Neutra",
                    PuntajeSatisfaccion = random.Next(1, 6),
                    FechaProcesamiento = DateTime.Now
                });
            }

            return mockData;
        }

        private class ApiComment
        {
            public int UserId { get; set; }
            public int ProductId { get; set; }
            public DateTime CreatedAt { get; set; }
            public string Text { get; set; }
            public int Rating { get; set; }
        }
    }
}