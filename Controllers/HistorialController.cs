using CreditoMiVivienda.Web.Data;
using CreditoMiVivienda.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CreditoMiVivienda.Web.Controllers
{
    [Authorize]
    public class HistorialController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HistorialController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Historial
        public IActionResult Index()
        {
            var lista = (
                from s in _context.SimulacionesCredito
                join c in _context.Clientes on s.ClienteId equals c.Id into gjc
                from c in gjc.DefaultIfEmpty()
                join p in _context.Propiedades on s.PropiedadId equals p.Id into gjp
                from p in gjp.DefaultIfEmpty()
                orderby s.FechaSimulacion descending
                select new SimulacionHistorial
                {
                    Id = s.Id,
                    Cliente = c != null ? (c.Nombres + " " + c.Apellidos) : "(sin cliente)",
                    Propiedad = p != null ? (p.NombreProyecto + " - " + p.Distrito) : "(sin propiedad)",
                    Monto = s.Monto,
                    PlazoMeses = s.PlazoMeses,
                    TasaEfectivaAnual = s.TasaEfectivaAnual,
                    Moneda = s.Moneda,
                    Van = s.Van,
                    Tir = s.Tir,
                    FechaSimulacion = s.FechaSimulacion
                }).ToList();

            return View(lista);
        }

        // GET: /Historial/Delete/5
        public IActionResult Delete(int id)
        {
            var sim = _context.SimulacionesCredito
                .FirstOrDefault(s => s.Id == id);

            if (sim == null) return NotFound();

            return View(sim);
        }

        // POST: /Historial/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var sim = _context.SimulacionesCredito.Find(id);
            if (sim != null)
            {
                _context.SimulacionesCredito.Remove(sim);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
