using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;

namespace CHPostal.Models
{
    public class Client
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        public string City { get; set; } = string.Empty;
        [Required(ErrorMessage = "El motivo es obligatorio.")]
        public string Reason { get; set; } = string.Empty;
        [Required(ErrorMessage = "El contacto es obligatorio.")]
        public string Contact { get; set; } = string.Empty;
        public ICollection<Letter> Letters { get; set; } = new List<Letter>();
    }
}
