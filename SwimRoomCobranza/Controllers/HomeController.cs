using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimRoomCobranza.Data;
using SwimRoomCobranza.ViewModels;

namespace SwimRoomCobranza.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Dashboard: vista general de la cobranza y diferimiento
        public async Task<IActionResult> Index()
        {
            // NOTA: aquí puedes reemplazar por consultas reales a MariaDB.
            // Por ahora, valores simples de ejemplo para que el front funcione.
            var vm = new DashboardViewModel
            {
                TotalClientes = await _context.Clientes.CountAsync(),
                TotalCreditosActivos = await _context.Creditos.CountAsync(),
                MontoTotalCartera = await _context.Creditos.SumAsync(c => c.MontoTotal),
                MontoTotalVencido = await _context.Creditos.SumAsync(c => c.SaldoPendiente),
            };

            if (vm.MontoTotalCartera > 0)
            {
                vm.PorcentajeMorosidad = (vm.MontoTotalVencido / vm.MontoTotalCartera) * 100m;
            }

            // Para simplificar, no llenamos todavía las listas de cobranzas.
            return View(vm);
        }
    }
}
