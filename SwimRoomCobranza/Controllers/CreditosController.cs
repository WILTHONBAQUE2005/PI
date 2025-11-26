using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimRoomCobranza.Data;
using SwimRoomCobranza.Models;
using SwimRoomCobranza.ViewModels;

namespace SwimRoomCobranza.Controllers
{
    public class CreditosController : Controller
    {
        private readonly AppDbContext _context;

        public CreditosController(AppDbContext context)
        {
            _context = context;
        }

        // LISTADO DE CRÉDITOS
        public async Task<IActionResult> Index(string? search, string? estado)
        {
            var query = _context.Creditos
                .Include(c => c.Cliente)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(c =>
                    c.NumeroPedido.Contains(search) ||
                    c.Cliente.Nombres.Contains(search) ||
                    c.Cliente.Apellidos.Contains(search) ||
                    c.Cliente.Cedula.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
            {
                query = query.Where(c => c.Estado == estado);
            }

            var lista = await query
                .OrderByDescending(c => c.FechaCredito)
                .Select(c => new CreditoListItemViewModel
                {
                    CreditoId = c.Id,
                    NumeroPedido = c.NumeroPedido,
                    Cliente = c.Cliente.Nombres + " " + c.Cliente.Apellidos,
                    FechaCredito = c.FechaCredito,
                    MontoTotal = c.MontoTotal,
                    NumeroCuotas = c.NumeroCuotas,
                    NumeroCuotasPagadas = c.NumeroCuotasPagadas,
                    Estado = c.Estado,
                    SaldoPendiente = c.SaldoPendiente,
                    CantidadPrendas = c.CantidadPrendas
                })
                .ToListAsync();

            ViewBag.EstadoSeleccionado = estado ?? "Todos";
            ViewBag.Busqueda = search;

            return View(lista);
        }

        // DETALLE DEL CRÉDITO + PLAN DE CUOTAS
        public async Task<IActionResult> Details(int id)
        {
            var credito = await _context.Creditos
                .Include(c => c.Cliente)
                .Include(c => c.Cuotas.OrderBy(q => q.FechaVencimiento))
                .FirstOrDefaultAsync(c => c.Id == id);

            if (credito == null)
                return NotFound();

            return View(credito);
        }

        // CREAR CRÉDITO – GET
        public async Task<IActionResult> Create()
        {
            var clientes = await _context.Clientes
                .OrderBy(c => c.Nombres)
                .ThenBy(c => c.Apellidos)
                .ToListAsync();

            ViewBag.Clientes = clientes;

            return View(new CrearCreditoViewModel
            {
                FechaCredito = DateTime.Today,
                FechaPrimeraCuota = DateTime.Today.AddMonths(1),
                NumeroCuotas = 3
            });
        }

        // CREAR CRÉDITO – POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CrearCreditoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var clientes = await _context.Clientes
                    .OrderBy(c => c.Nombres)
                    .ThenBy(c => c.Apellidos)
                    .ToListAsync();

                ViewBag.Clientes = clientes;
                return View(model);
            }

            var montoCuota = model.NumeroCuotas > 0
                ? Math.Round(model.MontoTotal / model.NumeroCuotas, 2)
                : model.MontoTotal;

            var credito = new Credito
            {
                ClienteId = model.ClienteId,
                NumeroPedido = model.NumeroPedido,
                FechaCredito = model.FechaCredito.Date,
                MontoTotal = model.MontoTotal,
                NumeroCuotas = model.NumeroCuotas,
                NumeroCuotasPagadas = 0,
                MontoCuota = montoCuota,
                CantidadPrendas = model.CantidadPrendas,
                Estado = "Activo",
                Observacion = model.Observacion,
                SaldoPendiente = model.MontoTotal
            };

            // Generar cuotas automáticas
            var fecha = model.FechaPrimeraCuota.Date;
            for (int i = 1; i <= model.NumeroCuotas; i++)
            {
                var cuota = new Cuota
                {
                    Credito = credito,
                    NumeroCuota = i,
                    FechaVencimiento = fecha,
                    Monto = montoCuota,
                    Pagada = false,
                    Deuda = montoCuota
                };

                credito.Cuotas.Add(cuota);
                fecha = fecha.AddMonths(1);
            }

            _context.Creditos.Add(credito);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = credito.Id });
        }

        // EDITAR CRÉDITO – GET
        public async Task<IActionResult> Edit(int id)
        {
            var credito = await _context.Creditos
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (credito == null)
                return NotFound();

            var model = new EditarCreditoViewModel
            {
                CreditoId = credito.Id,
                NumeroPedido = credito.NumeroPedido,
                Estado = credito.Estado,
                Observacion = credito.Observacion,
                CantidadPrendas = credito.CantidadPrendas
            };

            return View(model);
        }

        // EDITAR CRÉDITO – POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditarCreditoViewModel model)
        {
            var credito = await _context.Creditos
                .FirstOrDefaultAsync(c => c.Id == model.CreditoId);

            if (credito == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            credito.NumeroPedido = model.NumeroPedido;
            credito.Estado = model.Estado;
            credito.Observacion = model.Observacion;
            credito.CantidadPrendas = model.CantidadPrendas;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = credito.Id });
        }

        // ELIMINAR – GET
        public async Task<IActionResult> Delete(int id)
        {
            var credito = await _context.Creditos
                .Include(c => c.Cliente)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (credito == null)
                return NotFound();

            return View(credito);
        }

        // ELIMINAR – POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var credito = await _context.Creditos
                .Include(c => c.Cuotas)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (credito == null)
                return NotFound();

            _context.Cuotas.RemoveRange(credito.Cuotas);
            _context.Creditos.Remove(credito);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DIFERIR – GET
        public async Task<IActionResult> Diferir(int id)
        {
            var credito = await _context.Creditos
                .Include(c => c.Cliente)
                .Include(c => c.Cuotas)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (credito == null)
                return NotFound();

            var cuotasPendientes = credito.Cuotas.Where(q => !q.Pagada).ToList();

            var vm = new DiferirCreditoViewModel
            {
                CreditoId = credito.Id,
                ClienteNombre = $"{credito.Cliente.Nombres} {credito.Cliente.Apellidos}",
                NumeroPedido = credito.NumeroPedido,
                MontoPendiente = credito.SaldoPendiente,
                CuotasRestantesActuales = cuotasPendientes.Count,
                NuevasCuotas = Math.Max(cuotasPendientes.Count, 1),
                NuevaFechaPrimeraCuota = cuotasPendientes.Any()
                    ? cuotasPendientes.Min(q => q.FechaVencimiento)
                    : DateTime.Today.AddMonths(1)
            };

            return View(vm);
        }

        // DIFERIR – POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Diferir(DiferirCreditoViewModel model)
        {
            var credito = await _context.Creditos
                .Include(c => c.Cliente)
                .Include(c => c.Cuotas)
                .FirstOrDefaultAsync(c => c.Id == model.CreditoId);

            if (credito == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                model.ClienteNombre = $"{credito.Cliente.Nombres} {credito.Cliente.Apellidos}";
                model.NumeroPedido = credito.NumeroPedido;
                model.MontoPendiente = credito.SaldoPendiente;
                model.CuotasRestantesActuales = credito.Cuotas.Count(q => !q.Pagada);
                return View(model);
            }

            var cuotasPendientes = credito.Cuotas.Where(q => !q.Pagada).ToList();
            var cuotasPagadas = credito.Cuotas.Count(q => q.Pagada);

            var numeroCuotasAntes = credito.NumeroCuotas;
            var saldoAntes = credito.SaldoPendiente;

            var saldo = credito.SaldoPendiente;
            var nuevasCuotas = model.NuevasCuotas;
            var montoCuota = nuevasCuotas > 0 ? Math.Round(saldo / nuevasCuotas, 2) : saldo;

            // Borrar cuotas pendientes actuales
            _context.Cuotas.RemoveRange(cuotasPendientes);

            // Generar nuevo plan
            var fecha = model.NuevaFechaPrimeraCuota.Date;
            for (int i = 1; i <= nuevasCuotas; i++)
            {
                var cuota = new Cuota
                {
                    CreditoId = credito.Id,
                    NumeroCuota = cuotasPagadas + i,
                    FechaVencimiento = fecha,
                    Monto = montoCuota,
                    Pagada = false,
                    Deuda = montoCuota
                };

                _context.Cuotas.Add(cuota);
                fecha = fecha.AddMonths(1);
            }

            credito.NumeroCuotas = cuotasPagadas + nuevasCuotas;
            credito.MontoCuota = montoCuota;
            credito.Estado = "Diferido";

            var diferimiento = new Diferimiento
            {
                CreditoId = credito.Id,
                FechaDiferimiento = DateTime.Now,
                NumeroCuotasAntes = numeroCuotasAntes,
                NumeroCuotasDespues = credito.NumeroCuotas,
                SaldoPendienteAntes = saldoAntes,
                SaldoPendienteDespues = credito.SaldoPendiente,
                Motivo = model.Observacion
            };

            _context.Diferimientos.Add(diferimiento);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = credito.Id });
        }
    }
}
