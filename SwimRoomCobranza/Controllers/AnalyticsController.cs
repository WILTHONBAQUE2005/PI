using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimRoomCobranza.Data;
using SwimRoomCobranza.ViewModels;

namespace SwimRoomCobranza.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly AppDbContext _context;

        public AnalyticsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;

            var totalCreditos = await _context.Creditos.CountAsync();
            var creditosActivos = await _context.Creditos.CountAsync(c =>
                c.Estado == "Activo" || c.Estado == "Diferido");
            var creditosVencidos = await _context.Creditos.CountAsync(c => c.Estado == "Vencido");

            var montoTotalColocado = await _context.Creditos
                .SumAsync(c => (decimal?)c.MontoTotal) ?? 0m;

            var saldoTotalPendiente = await _context.Creditos
                .SumAsync(c => (decimal?)c.SaldoPendiente) ?? 0m;

            decimal porcentajeMorosidad = 0;
            if (montoTotalColocado > 0)
            {
                porcentajeMorosidad = Math.Round(
                    (saldoTotalPendiente / montoTotalColocado) * 100m, 2);
            }

            var fechaInicio = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-11);

            var colocacionPorMes = await _context.Creditos
                .Where(c => c.FechaCredito >= fechaInicio)
                .GroupBy(c => new { c.FechaCredito.Year, c.FechaCredito.Month })
                .Select(g => new SerieMensualViewModel
                {
                    Anio = g.Key.Year,
                    Mes = g.Key.Month,
                    Monto = g.Sum(c => c.MontoTotal)
                })
                .OrderBy(g => g.Anio).ThenBy(g => g.Mes)
                .ToListAsync();

            var cobranzaPorMes = await _context.Cuotas
                .Where(q => q.Pagada && q.FechaPago != null && q.FechaPago >= fechaInicio)
                .GroupBy(q => new { q.FechaPago!.Value.Year, q.FechaPago!.Value.Month })
                .Select(g => new SerieMensualViewModel
                {
                    Anio = g.Key.Year,
                    Mes = g.Key.Month,
                    Monto = g.Sum(q => q.Monto)
                })
                .OrderBy(g => g.Anio).ThenBy(g => g.Mes)
                .ToListAsync();

            var topDeudores = await _context.Creditos
                .Include(c => c.Cliente)
                .GroupBy(c => new { c.ClienteId, c.Cliente.Nombres, c.Cliente.Apellidos })
                .Select(g => new TopClienteDeudaViewModel
                {
                    ClienteId = g.Key.ClienteId,
                    Cliente = g.Key.Nombres + " " + g.Key.Apellidos,
                    SaldoPendiente = g.Sum(c => c.SaldoPendiente)
                })
                .OrderByDescending(x => x.SaldoPendiente)
                .Take(5)
                .ToListAsync();

            var model = new AnalyticsViewModel
            {
                TotalCreditos = totalCreditos,
                CreditosActivos = creditosActivos,
                CreditosVencidos = creditosVencidos,
                MontoTotalColocado = montoTotalColocado,
                SaldoTotalPendiente = saldoTotalPendiente,
                PorcentajeMorosidad = porcentajeMorosidad,
                ColocacionPorMes = colocacionPorMes,
                CobranzaPorMes = cobranzaPorMes,
                TopDeudores = topDeudores
            };

            return View(model);
        }
    }
}
