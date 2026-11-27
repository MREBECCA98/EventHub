using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EventHub.Models
{
    public class Ticket
    {
        public Guid Id { get; set; }

        public DateTime DataAcquisto { get; set; }

        [Required]
        [StringLength(50)]
        public string Codice { get; set; } = string.Empty;

        //Collegamento alla tabella Evento
        public Guid EventoId { get; set; }
        public Evento? Evento { get; set; }

        //Collegamento alla tabella Utente
        [Required]
        public string UtenteId { get; set; } = string.Empty;
        public IdentityUser? Utente { get; set; }

    }
}
