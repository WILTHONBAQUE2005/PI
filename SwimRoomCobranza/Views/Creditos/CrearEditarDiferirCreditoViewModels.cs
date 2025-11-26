using System;
using System.ComponentModel.DataAnnotations;

namespace SwimRoomCobranza.ViewModels
{
    public class CrearCreditoViewModel
    {
        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Número de pedido")]
        public string NumeroPedido { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue)]
        [Display(Name = "Monto total")]
        public decimal MontoTotal { get; set; }

        [Required]
        [Range(1, 240)]
        [Display(Name = "Número de cuotas")]
        public int NumeroCuotas { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha del crédito")]
        public DateTime FechaCredito { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Primera fecha de vencimiento")]
        public DateTime FechaPrimeraCuota { get; set; } = DateTime.Today.AddMonths(1);

        [Display(Name = "Cantidad de prendas")]
        public int CantidadPrendas { get; set; }

        [StringLength(500)]
        [Display(Name = "Observación")]
        public string? Observacion { get; set; }
    }

    public class EditarCreditoViewModel
    {
        public int CreditoId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Número de pedido")]
        public string NumeroPedido { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Activo";

        [Display(Name = "Cantidad de prendas")]
        public int CantidadPrendas { get; set; }

        [StringLength(500)]
        [Display(Name = "Observación")]
        public string? Observacion { get; set; }
    }

    public class DiferirCreditoViewModel
    {
        public int CreditoId { get; set; }

        // Solo lectura (info al usuario)
        public string ClienteNombre { get; set; } = string.Empty;
        public string NumeroPedido { get; set; } = string.Empty;
        public decimal MontoPendiente { get; set; }
        public int CuotasRestantesActuales { get; set; }

        // Datos del nuevo plan
        [Required]
        [Range(1, 240, ErrorMessage = "Debes definir al menos 1 cuota.")]
        [Display(Name = "Nuevas cuotas")]
        public int NuevasCuotas { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Nueva fecha de primera cuota")]
        public DateTime NuevaFechaPrimeraCuota { get; set; }

        [StringLength(500)]
        [Display(Name = "Motivo / Observación")]
        public string? Observacion { get; set; }
    }
}
