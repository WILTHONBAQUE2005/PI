namespace SwimRoomCobranza.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        // Datos básicos
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        
        public string Cedula { get; set; } = null!;

        // Información de comportamiento de pago (para analítica/IA)
        public int CreditosActivos { get; set; }
        public decimal MontoTotalVencido { get; set; }
        public string SegmentoRiesgo { get; set; } = "Normal"; // Bajo, Medio, Alto
    }
}
