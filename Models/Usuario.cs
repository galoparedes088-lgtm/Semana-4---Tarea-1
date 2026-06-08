using System.ComponentModel.DataAnnotations;

namespace Encuesta_MVC.Models
{
    public class Usuario
    {
        [Key]
        public int id { get; set; }

        [MaxLength(255)]
        public string Nombre { get; set; }

        [MaxLength(255)]
        public string Email { get; set; }

        [MaxLength(255)]
        public string Rol { get; set; }

        public bool EsActivo { get; set; }
    }
}