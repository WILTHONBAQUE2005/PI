using System;

namespace SwimRoomCobranza.ViewModels
{
    public class CreditoListItemViewModel
    {
        public int CreditoId { get; set; }
        public string NumeroPedido { get; set; } = null!;
        public string Cliente { get; set; } = null!;
        public DateTime FechaCredito { get; set; }
        public decimal MontoTotal { get; set; }
        public int NumeroCuotas { get; set; }
        public int NumeroCuotasPagadas { get; set; }
        public string Estado { get; set; } = null!;
        public decimal SaldoPendiente { get; set; }
        public int CantidadPrendas { get; set; }
    }
}
