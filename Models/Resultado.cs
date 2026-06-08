using System.ComponentModel.DataAnnotations;

namespace Encuesta_MVC.Models
{
    public class Resultado
    {
        [Key]
        public int id { get; set; }

        public int UsuarioId { get; set; }  // Relaciona con Usuario
        public int EncuestaId { get; set; } // Relaciona con Encuesta
        public int PreguntaId { get; set; } // Relaciona con Pregunta

        [MaxLength(255)]
        public string RespuestaUsuario { get; set; }
    }
}