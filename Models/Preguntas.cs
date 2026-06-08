using System.ComponentModel.DataAnnotations;

namespace Encuesta_MVC.Models
{
    public class Preguntas
    {
        [Key]
        public int id { get; set; }

        [MaxLength(255)]
        public string Enunciado { get; set; }

        public int Orden { get; set; }

        public int Peso { get; set; }

        [MaxLength(255)]
        public string Descipcion { get; set; }
    }
}