using System.ComponentModel.DataAnnotations;

namespace CHPostal.Models
{
    public enum LetterState { Borrador = 0, Revisado = 1, Enviado = 2 }

    public class Letter
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Seleccione un cliente.")]
        public int ClientId { get; set; }
        public Client? Client { get; set; }

        public int? DollId { get; set; }
        public Doll? Doll { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;
        public LetterState State { get; set; } = LetterState.Borrador;

        [Required(ErrorMessage = "El resumen es obligatorio.")]
        [StringLength(2000, ErrorMessage = "El resumen no puede superar {1} caracteres.")]
        public string Summary { get; set; } = string.Empty;
    }

}