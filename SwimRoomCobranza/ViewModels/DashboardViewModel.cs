using System.Collections.Generic;

namespace SwimRoomCobranza.ViewModels
{
    public class DashboardViewModel
    {
        // KPIs de alto nivel para la gerencia (apoyo a la toma de decisiones)
        public int TotalClientes { get; set; }
        public int TotalCreditosActivos { get; set; }
        public decimal MontoTotalCartera { get; set; }
        public decimal MontoTotalVencido { get; set; }
        public decimal PorcentajeMorosidad { get; set; }

        // Segmentación de riesgo (pensado para modelos de IA)
        public int ClientesRiesgoBajo { get; set; }
        public int ClientesRiesgoMedio { get; set; }
        public int ClientesRiesgoAlto { get; set; }

        // Próximos vencimientos para gestión de cobranza
        public List<CobranzaItemViewModel> CuotasProximas { get; set; } = new();
        public List<CobranzaItemViewModel> CuotasVencidas { get; set; } = new();
    }
}
