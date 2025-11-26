using System;
using System.Collections.Generic;

namespace SwimRoomCobranza.ViewModels
{
    public class SerieMensualViewModel
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public decimal Monto { get; set; }

        public string Etiqueta => $"{Mes:D2}/{Anio}";
    }

    public class TopClienteDeudaViewModel
    {
        public int ClienteId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public decimal SaldoPendiente { get; set; }
    }

    public class AnalyticsViewModel
    {
        public int TotalCreditos { get; set; }
        public int CreditosActivos { get; set; }
        public int CreditosVencidos { get; set; }

        public decimal MontoTotalColocado { get; set; }
        public decimal SaldoTotalPendiente { get; set; }
        public decimal PorcentajeMorosidad { get; set; }

        public List<SerieMensualViewModel> ColocacionPorMes { get; set; } = new();
        public List<SerieMensualViewModel> CobranzaPorMes { get; set; } = new();
        public List<TopClienteDeudaViewModel> TopDeudores { get; set; } = new();
    }
}
