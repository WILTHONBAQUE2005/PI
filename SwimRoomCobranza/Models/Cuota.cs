using System;

namespace SwimRoomCobranza.Models
{
    public class Cuota
    {
        public int Id { get; set; }
        public int CreditoId { get; set; }
        public Credito Credito { get; set; } = null!;

        public int NumeroCuota { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal Monto { get; set; }
        public decimal Deuda { get; set; }

        public bool Pagada { get; set; }
        public DateTime? FechaPago { get; set; }

        // Para gestión de cobranza
        public bool RecordatorioEnviado { get; set; }
        public string EstadoCobranza { get; set; } = "Al día"; // Al día, Próximo a vencer, Vencida
    }
}
