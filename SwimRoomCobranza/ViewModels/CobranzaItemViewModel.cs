using System;

namespace SwimRoomCobranza.ViewModels
{
    public class CobranzaItemViewModel
    {
        public int CuotaId { get; set; }
        public string ClienteNombre { get; set; } = null!;
        public string NumeroPedido { get; set; } = null!;
        public int NumeroCuota { get; set; }

        public DateTime FechaVencimiento { get; set; }
        public decimal Monto { get; set; }
        public string EstadoCobranza { get; set; } = null!; // Al día / Próximo a vencer / Vencida
        public string SegmentoRiesgo { get; set; } = "Normal";
    }
}
