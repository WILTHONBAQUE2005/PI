using System;
using System.ComponentModel.DataAnnotations;

namespace SwimRoomCobranza.Models
{
    public class Diferimiento
    {
        public int Id { get; set; }

        public int CreditoId { get; set; }
        public Credito Credito { get; set; } = null!;

        public DateTime FechaDiferimiento { get; set; } = DateTime.Now;

        public int NumeroCuotasAntes { get; set; }
        public int NumeroCuotasDespues { get; set; }

        public decimal SaldoPendienteAntes { get; set; }
        public decimal SaldoPendienteDespues { get; set; }

        [StringLength(500)]
        public string? Motivo { get; set; }
    }
}
