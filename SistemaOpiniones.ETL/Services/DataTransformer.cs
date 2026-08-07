using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaOpiniones.ETL.Models;
using System.Text.RegularExpressions;

namespace SistemaOpiniones.ETL.Services
{
    public class DataTransformer
    {
        private readonly List<string> _palabrasPositivas = new()
        {
            "excelente", "bueno", "genial", "fantástico", "perfecto", "increíble",
            "maravilloso", "espectacular", "mejor", "recomiendo", "satisfecho",
            "rápido", "fácil", "calidad", "amigable", "intuitivo", "potente"
        };

        private readonly List<string> _palabrasNegativas = new()
        {
            "malo", "pésimo", "terrible", "horrible", "decepcionante", "falla",
            "defectuoso", "lento", "difícil", "complicado", "caro", "roto",
            "problema", "error", "no funciona", "triste", "frustrante"
        };

        public List<Opinion> TransformarOpiniones(List<Opinion> opiniones)
        {
            var transformadas = new List<Opinion>();

            foreach (var opinion in opiniones)
            {
                // 1. Limpiar comentario
                opinion.ComentarioLimpio = LimpiarTexto(opinion.Comentario);

                // 2. Clasificar opinión
                opinion.Clasificacion = ClasificarOpinion(opinion.ComentarioLimpio);

                // 3. Normalizar puntaje (si es 0, asignar basado en clasificación)
                if (opinion.PuntajeSatisfaccion == 0)
                {
                    opinion.PuntajeSatisfaccion = AsignarPuntaje(opinion.Clasificacion);
                }

                transformadas.Add(opinion);
            }

            return transformadas;
        }

        private string LimpiarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "";

            // Eliminar caracteres especiales
            texto = Regex.Replace(texto, @"[^a-zA-ZáéíóúÁÉÍÓÚñÑ\s]", " ");
            // Eliminar espacios múltiples
            texto = Regex.Replace(texto, @"\s+", " ");
            // Convertir a minúsculas
            texto = texto.ToLower().Trim();

            return texto;
        }

        private string ClasificarOpinion(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return "Neutra";

            var palabras = texto.Split(' ');
            int puntosPositivos = 0;
            int puntosNegativos = 0;

            foreach (var palabra in palabras)
            {
                if (_palabrasPositivas.Contains(palabra))
                    puntosPositivos++;
                if (_palabrasNegativas.Contains(palabra))
                    puntosNegativos++;
            }

            if (puntosPositivos > puntosNegativos)
                return "Positiva";
            else if (puntosNegativos > puntosPositivos)
                return "Negativa";
            else
                return "Neutra";
        }

        private int AsignarPuntaje(string clasificacion)
        {
            return clasificacion switch
            {
                "Positiva" => 4,
                "Negativa" => 2,
                _ => 3
            };
        }
    }
}