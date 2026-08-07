using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaOpiniones.ETL.Models;

namespace SistemaOpiniones.ETL.Services
{
    public interface IDataExtractor
    {
        Task<List<Opinion>> ExtractOpinionsAsync();
    }
}