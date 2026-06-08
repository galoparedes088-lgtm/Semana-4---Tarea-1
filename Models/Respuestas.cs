using System.ComponentModel.DataAnnotations;

namespace Encuesta_MVC.Models
{
    public class Respuestas
    {
        [Key]
        public int id { get; set; }

        [MaxLength(255)]
        public string Respuesta { get; set; }

        // Relación
        public int PreguntasId { get; set; }
        public Preguntas Preguntas { get; set; }

        public DateTime Fecha_Registro { get; set; }
    }
}