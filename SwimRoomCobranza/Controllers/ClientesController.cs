using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwimRoomCobranza.Data;
using SwimRoomCobranza.Models;

namespace SwimRoomCobranza.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Clientes
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Nombres.Contains(search) ||
                    c.Apellidos.Contains(search) ||
                    c.Correo.Contains(search) ||
                    c.Telefono.Contains(search));
            }

            var clientes = await query
                .OrderBy(c => c.Apellidos)
                .ThenBy(c => c.Nombres)
                .ToListAsync();

            return View(clientes);
        }

        // GET: /Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            _context.Add(cliente);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cliente registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Clientes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: /Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            _context.Update(cliente);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cliente actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Clientes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: /Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cliente eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Clientes/Details/5 (opcional)
        public async Task<IActionResult> Details(int id)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }
    }
}
