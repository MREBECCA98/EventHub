using System.ComponentModel.DataAnnotations;

namespace EventHub.Models
{
    public class Evento
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Titolo { get; set; } = string.Empty;

        [Required]
        public DateTime Data { get; set; }

        [Required]
        [StringLength(150)]
        public string Luogo { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public int PostiTotali { get; set; }

        [Range(0, 10000)]
        public decimal Prezzo { get; set; }

        [StringLength(500)]
        public string? Descrizione { get; set; }
    }
}
