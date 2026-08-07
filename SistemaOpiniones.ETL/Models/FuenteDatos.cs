using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaOpiniones.ETL.Models
{
    public class FuenteDatos
    {
        public int IdFuente { get; set; }
        public string TipoFuente { get; set; } // CSV, Web, RedSocial
        public string NombreFuente { get; set; }
        public DateTime FechaCarga { get; set; }
    }
}