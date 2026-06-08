using System.ComponentModel.DataAnnotations;

namespace Encuesta_MVC.Models
{
    public class Encuesta
    {
        [Key]
        public int id { get; set; }
        public string Titulo { get; set; }
        public string Categoria { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Activa { get; set; }
    }
}