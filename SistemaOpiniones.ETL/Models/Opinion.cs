using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaOpiniones.ETL.Models
{
    public class Opinion
    {
        public int IdOpinion { get; set; }
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public int IdFuente { get; set; }
        public DateTime Fecha { get; set; }
        public string Comentario { get; set; }
        public string Clasificacion { get; set; } // Positiva, Negativa, Neutra
        public int PuntajeSatisfaccion { get; set; } // 1-5
        public string ComentarioLimpio { get; set; }
        public DateTime FechaProcesamiento { get; set; }
    }
}