using System.ComponentModel.DataAnnotations;

namespace Encuesta_MVC.Models
{
    public class ErrorViewModel
    {
        [MaxLength(255)]
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}