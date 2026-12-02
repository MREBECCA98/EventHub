using System.ComponentModel.DataAnnotations;

namespace EventHub.Models
{
    public class Evento
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Il titolo è obbligatorio")]
        [StringLength(150, ErrorMessage = "Il titolo può avere al massimo 150 caratteri")]
        public string Titolo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La data è obbligatoria")]
        public DateTime? Data { get; set; }

        [Required(ErrorMessage = "Il luogo è obbligatorio")]
        [StringLength(150, ErrorMessage = "Il luogo può avere al massimo 150 caratteri")]
        public string Luogo { get; set; } = string.Empty;

        [Required(ErrorMessage = "I posti sono obbligatori")]
        [Range(1, 1000000, ErrorMessage = "I posti devono essere tra 1 e 1.000.000")]
        public int? PostiTotali { get; set; }

        [Required(ErrorMessage = "Il prezzo è obbligatorio")]
        [Range(0, 10000, ErrorMessage = "Il prezzo deve essere tra 0 e 10.000")]
        public decimal? Prezzo { get; set; }

        [Required(ErrorMessage = "La descrizione è obbligatoria")]
        [StringLength(500, ErrorMessage = "La descrizione può avere al massimo 500 caratteri")]
        public string Descrizione { get; set; } = string.Empty;
    }
}
