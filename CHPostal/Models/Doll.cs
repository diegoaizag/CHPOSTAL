using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;

namespace CHPostal.Models
{
    public class Doll
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Name { get; set; } = string.Empty;
        [Range(1, 100, ErrorMessage = "La edad debe estar entre {1} y {2} años.")]
        [Required(ErrorMessage = "El Edad es obligatorio.")]
        public int Age { get; set; }
        public bool IsActive { get; set; } = true;
        public int LettersWritten { get; set; }
        public ICollection<Letter> Letters { get; set; } = new List<Letter>();
    }
}