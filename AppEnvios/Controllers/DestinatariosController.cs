using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppEnvios.Data;
using AppEnvios.Models;

namespace AppEnvios.Controllers
{
    public class DestinatariosController : Controller
    {
        private readonly AppDbContext _context;

        public DestinatariosController(AppDbContext context)
        {
            _context = context;
        }

        //LISTA
        public async Task<IActionResult> Index()
        {
            var destinatarios = await _context.Destinatarios
            .Include(d => d.Cliente)
            .ToListAsync();
            return View(destinatarios);
        }

        //MOSTRAR CREAR
        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.ToList();
            return View();
        }

        //GUARDAR
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Destinatario destinatario)
        {
            if (ModelState.IsValid)
            {
                destinatario.UsuarioCreacion = "Admin";
                destinatario.FechaCreacion = DateTime.Now;
                _context.Add(destinatario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clientes = _context.Clientes.ToList();
            return View(destinatario);
        }

        //EDI
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var destinatario = await _context.Destinatarios.FindAsync(id);

            if (destinatario == null) return NotFound();
            ViewBag.Clientes = _context.Clientes.ToList();

            return View(destinatario);
        }

        //ACTUALI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Destinatario destinatario)
        {
            if (id != destinatario.DestinatarioId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    destinatario.UsuarioCreacion = "Admin";
                    destinatario.FechaModificacion = DateTime.Now;
                    destinatario.UsuarioModificacion = "Admin";
                    _context.Update(destinatario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Destinatarios.Any(e => e.DestinatarioId == destinatario.DestinatarioId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clientes = _context.Clientes.ToList();

            return View(destinatario);
        }

        //ELIMINAR
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var destinatario = await _context.Destinatarios
                .FirstOrDefaultAsync(d => d.DestinatarioId == id);

            if (destinatario == null) return NotFound();

            return View(destinatario);
        }

        //ELIMINAR DEFINITIVOO
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var destinatario = await _context.Destinatarios.FindAsync(id);

            if (destinatario != null)
            {
                _context.Destinatarios.Remove(destinatario);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}