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
                var response = await _httpClient.GetStringAsync(_apiUrl);

                var apiComments = JsonConvert.DeserializeObject<List<ApiComment>>(response)
                    ?? new List<ApiComment>();

                foreach (var comment in apiComments)
                {
                    opinions.Add(new Opinion
                    {
                        IdCliente = ((comment.Id - 1) % 3) + 1,
                        IdProducto = ((comment.PostId - 1) % 3) + 1,
                        IdFuente = 3,
                        Fecha = DateTime.Now.AddDays(-(comment.Id % 30)),
                        Comentario = comment.Body,
                        Clasificacion = "Neutra",
                        PuntajeSatisfaccion = 0,
                        FechaProcesamiento = DateTime.Now
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al consumir API: {ex.Message}");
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
                    Comentario = i % 2 == 0
                        ? "Excelente producto y muy buena calidad"
                        : "No me gustó mucho el producto",
                    Clasificacion = "Neutra",
                    PuntajeSatisfaccion = random.Next(1, 6),
                    FechaProcesamiento = DateTime.Now
                });
            }

            return mockData;
        }

        private class ApiComment
        {
            public int PostId { get; set; }
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Body { get; set; } = string.Empty;
        }
    }
}