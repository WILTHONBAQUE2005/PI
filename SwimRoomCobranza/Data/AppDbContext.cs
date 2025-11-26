using Microsoft.EntityFrameworkCore;
using SwimRoomCobranza.Models;

namespace SwimRoomCobranza.Data
{
    // Contexto OLTP para la operación diaria (ventas, créditos, cuotas, clientes)
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Credito> Creditos { get; set; }
        public DbSet<Cuota> Cuotas { get; set; }
        public DbSet<Diferimiento> Diferimientos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de decimales para MySQL/MariaDB
            modelBuilder.Entity<Credito>(entity =>
            {
                entity.Property(c => c.MontoTotal).HasColumnType("decimal(10,2)");
                entity.Property(c => c.MontoCuota).HasColumnType("decimal(10,2)");
                entity.Property(c => c.SaldoPendiente).HasColumnType("decimal(10,2)");
            });

            modelBuilder.Entity<Cuota>(entity =>
            {
                entity.Property(c => c.Monto).HasColumnType("decimal(10,2)");
                entity.Property(c => c.Deuda).HasColumnType("decimal(10,2)");
            });

            // ========================
            // SEED: CLIENTES
            // ========================
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente
                {
                    Id = 1,
                    Nombres = "Ana María",
                    Apellidos = "Pérez",
                    Correo = "ana.perez@example.com",
                    Telefono = "0991112233",
                    CreditosActivos = 1,
                    MontoTotalVencido = 0m,
                    SegmentoRiesgo = "Bajo"
                },
                new Cliente
                {
                    Id = 2,
                    Nombres = "Carlos",
                    Apellidos = "Ruiz",
                    Correo = "carlos.ruiz@example.com",
                    Telefono = "0992223344",
                    CreditosActivos = 1,
                    MontoTotalVencido = 0m,
                    SegmentoRiesgo = "Medio"
                },
                new Cliente
                {
                    Id = 3,
                    Nombres = "Gema",
                    Apellidos = "Vega",
                    Correo = "gema.vega@example.com",
                    Telefono = "0993334455",
                    CreditosActivos = 1,
                    MontoTotalVencido = 80m,
                    SegmentoRiesgo = "Alto"
                }
            );

            // ========================
            // SEED: CRÉDITOS
            // ========================
            modelBuilder.Entity<Credito>().HasData(
                new Credito
                {
                    Id = 1,
                    ClienteId = 1,
                    NumeroPedido = "PED-001",
                    FechaCredito = new DateTime(2025, 1, 10),
                    MontoTotal = 300m,
                    NumeroCuotas = 5,
                    NumeroCuotasPagadas = 1,
                    MontoCuota = 60m,
                    SaldoPendiente = 120m,
                    CantidadPrendas = 5,
                    Estado = "Activo"
                },
                new Credito
                {
                    Id = 2,
                    ClienteId = 2,
                    NumeroPedido = "PED-002",
                    FechaCredito = new DateTime(2025, 2, 5),
                    MontoTotal = 150m,
                    NumeroCuotas = 3,
                    NumeroCuotasPagadas = 0,
                    MontoCuota = 50m,
                    SaldoPendiente = 50m,
                    CantidadPrendas = 3,
                    Estado = "Activo"
                },
                new Credito
                {
                    Id = 3,
                    ClienteId = 3,
                    NumeroPedido = "PED-003",
                    FechaCredito = new DateTime(2025, 3, 1),
                    MontoTotal = 200m,
                    NumeroCuotas = 5,
                    NumeroCuotasPagadas = 0,
                    MontoCuota = 40m,
                    SaldoPendiente = 80m,
                    CantidadPrendas = 4,
                    Estado = "Vencido"
                }
            );

            // ========================
            // SEED: CUOTAS
            // ========================
            modelBuilder.Entity<Cuota>().HasData(
                // Crédito 1 (Ana) – 1 pagada + 1 próxima
                new Cuota
                {
                    Id = 1,
                    CreditoId = 1,
                    NumeroCuota = 1,
                    FechaVencimiento = new DateTime(2025, 2, 10),
                    Monto = 60m,
                    Deuda = 0m,
                    Pagada = true,
                    FechaPago = new DateTime(2025, 2, 9),
                    RecordatorioEnviado = false,
                    EstadoCobranza = "Pagada"
                },
                new Cuota
                {
                    Id = 2,
                    CreditoId = 1,
                    NumeroCuota = 2,
                    FechaVencimiento = new DateTime(2025, 11, 28), // Próxima al 25/11/2025
                    Monto = 60m,
                    Deuda = 60m,
                    Pagada = false,
                    FechaPago = null,
                    RecordatorioEnviado = false,
                    EstadoCobranza = "Al día"
                },

                // Crédito 2 (Carlos) – 1 cuota al día
                new Cuota
                {
                    Id = 3,
                    CreditoId = 2,
                    NumeroCuota = 1,
                    FechaVencimiento = new DateTime(2025, 12, 5),
                    Monto = 50m,
                    Deuda = 50m,
                    Pagada = false,
                    FechaPago = null,
                    RecordatorioEnviado = false,
                    EstadoCobranza = "Al día"
                },

                // Crédito 3 (Gema) – 2 vencidas
                new Cuota
                {
                    Id = 4,
                    CreditoId = 3,
                    NumeroCuota = 1,
                    FechaVencimiento = new DateTime(2025, 11, 10),
                    Monto = 40m,
                    Deuda = 40m,
                    Pagada = false,
                    FechaPago = null,
                    RecordatorioEnviado = true,
                    EstadoCobranza = "Vencida"
                },
                new Cuota
                {
                    Id = 5,
                    CreditoId = 3,
                    NumeroCuota = 2,
                    FechaVencimiento = new DateTime(2025, 11, 20),
                    Monto = 40m,
                    Deuda = 40m,
                    Pagada = false,
                    FechaPago = null,
                    RecordatorioEnviado = true,
                    EstadoCobranza = "Vencida"
                }
            );
        }
    }
}
