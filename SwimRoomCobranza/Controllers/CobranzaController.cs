using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimRoomCobranza.Data;
using SwimRoomCobranza.ViewModels;

namespace SwimRoomCobranza.Controllers
{
    public class CobranzaController : Controller
    {
        private readonly AppDbContext _context;

        public CobranzaController(AppDbContext context)
        {
            _context = context;
        }

        // Gestión de cuotas próximas a vencer y vencidas
        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var proximosDias = hoy.AddDays(7);

            // Próximos vencimientos
            var proximas = await _context.Cuotas
                .Include(q => q.Credito)
                .ThenInclude(c => c.Cliente)
                .Where(q => !q.Pagada && q.FechaVencimiento >= hoy && q.FechaVencimiento <= proximosDias)
                .Select(q => new CobranzaItemViewModel
                {
                    CuotaId = q.Id,
                    ClienteNombre = q.Credito.Cliente.Nombres + " " + q.Credito.Cliente.Apellidos,
                    NumeroPedido = q.Credito.NumeroPedido,
                    NumeroCuota = q.NumeroCuota,
                    FechaVencimiento = q.FechaVencimiento,
                    Monto = q.Monto,
                    EstadoCobranza = "Próximo a vencer",
                    SegmentoRiesgo = q.Credito.Cliente.SegmentoRiesgo
                })
                .ToListAsync();

            // Vencidas
            var vencidas = await _context.Cuotas
                .Include(q => q.Credito)
                .ThenInclude(c => c.Cliente)
                .Where(q => !q.Pagada && q.FechaVencimiento < hoy)
                .Select(q => new CobranzaItemViewModel
                {
                    CuotaId = q.Id,
                    ClienteNombre = q.Credito.Cliente.Nombres + " " + q.Credito.Cliente.Apellidos,
                    NumeroPedido = q.Credito.NumeroPedido,
                    NumeroCuota = q.NumeroCuota,
                    FechaVencimiento = q.FechaVencimiento,
                    Monto = q.Monto,
                    EstadoCobranza = "Vencida",
                    SegmentoRiesgo = q.Credito.Cliente.SegmentoRiesgo
                })
                .ToListAsync();

            ViewBag.CuotasProximas = proximas;
            ViewBag.CuotasVencidas = vencidas;

            return View();
        }

        // Aquí luego puedes agregar acciones para:
        // - Registrar abonos
        // - Generar recordatorios (correo/SMS/WhatsApp)
        // - Ver historial de gestión
    }
}
