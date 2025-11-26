using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimRoomCobranza.Models
{
    public class Credito
    {
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string NumeroPedido { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime FechaCredito { get; set; } = DateTime.Today;

        // Monto total del crédito (pedido completo)
        [Range(0, double.MaxValue)]
        public decimal MontoTotal { get; set; }

        // Número total de cuotas pactadas (pagadas + pendientes)
        public int NumeroCuotas { get; set; }

        // Cuántas cuotas ya se han pagado
        public int NumeroCuotasPagadas { get; set; }

        // Monto estándar por cuota
        public decimal MontoCuota { get; set; }

        // Cantidad de prendas del pedido (para reportes)
        public int CantidadPrendas { get; set; }

        // Activo / Diferido / Vencido / Cancelado
        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        [StringLength(500)]
        public string? Observacion { get; set; }

        // Saldo pendiente actual (para dashboard y analítica)
        public decimal SaldoPendiente { get; set; }

        public ICollection<Cuota> Cuotas { get; set; } = new List<Cuota>();

        public ICollection<Diferimiento> Diferimientos { get; set; } = new List<Diferimiento>();
    }
}
