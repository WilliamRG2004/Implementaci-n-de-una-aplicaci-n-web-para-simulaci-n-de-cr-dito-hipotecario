using CreditoMiVivienda.Web.Data;
using CreditoMiVivienda.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;   

namespace CreditoMiVivienda.Web.Controllers
{
     [Authorize]   
    public class PropiedadController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PropiedadController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Propiedad
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Propiedades.ToListAsync();
            return View(lista);
        }

        // GET: /Propiedad/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Propiedad/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Propiedad propiedad)
        {
            if (!ModelState.IsValid)
            {
                return View(propiedad);
            }

            _context.Add(propiedad);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Propiedad/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var propiedad = await _context.Propiedades.FindAsync(id);
            if (propiedad == null) return NotFound();

            return View(propiedad);
        }

        // POST: /Propiedad/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Propiedad propiedad)
        {
            if (id != propiedad.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(propiedad);
            }

            _context.Update(propiedad);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Propiedad/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var propiedad = await _context.Propiedades
                .FirstOrDefaultAsync(p => p.Id == id);

            if (propiedad == null) return NotFound();

            return View(propiedad);
        }

        // POST: /Propiedad/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var propiedad = await _context.Propiedades.FindAsync(id);
            if (propiedad != null)
            {
                _context.Propiedades.Remove(propiedad);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
