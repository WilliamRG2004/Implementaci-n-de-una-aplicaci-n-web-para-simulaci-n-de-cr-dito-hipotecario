using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CreditoMiVivienda.Web.Data;
using CreditoMiVivienda.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CreditoMiVivienda.Web.Controllers
{
    [Authorize]
    public class ClienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Cliente
        public IActionResult Index()
        {
            var clientes = _context.Clientes.ToList();
            return View(clientes);
        }

        // GET: /Cliente/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Cliente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cliente cliente)
        {
            if (!ModelState.IsValid)
                return View(cliente);

            _context.Clientes.Add(cliente);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Cliente/Edit/5
        public IActionResult Edit(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: /Cliente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Cliente cliente)
        {
            if (id != cliente.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(cliente);

            _context.Update(cliente);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Cliente/Delete/5
        public IActionResult Delete(int id)
        {
            var cliente = _context.Clientes
                .FirstOrDefault(c => c.Id == id);

            if (cliente == null) return NotFound();

            return View(cliente);
        }

        // POST: /Cliente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
