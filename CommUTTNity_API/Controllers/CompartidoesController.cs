using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CommUTTNity_API.Data;
using CommUTTNity_API.Models;

namespace CommUTTNity_API.Controllers
{
    public class CompartidoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompartidoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Compartidoes
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Compartidos.Include(c => c.Noticia);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Compartidoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compartido = await _context.Compartidos
                .Include(c => c.Noticia)
                .FirstOrDefaultAsync(m => m.CompartidoID == id);
            if (compartido == null)
            {
                return NotFound();
            }

            return View(compartido);
        }

        // GET: Compartidoes/Create
        public IActionResult Create()
        {
            ViewData["NoticiaID"] = new SelectList(_context.Noticias, "NoticiaID", "Descripcion");
            return View();
        }

        // POST: Compartidoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CompartidoID,NoticiaID,Plataforma,FechaCompartido")] compartido compartido)
        {
            if (ModelState.IsValid)
            {
                _context.Add(compartido);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["NoticiaID"] = new SelectList(_context.Noticias, "NoticiaID", "Descripcion", compartido.NoticiaID);
            return View(compartido);
        }

        // GET: Compartidoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compartido = await _context.Compartidos.FindAsync(id);
            if (compartido == null)
            {
                return NotFound();
            }
            ViewData["NoticiaID"] = new SelectList(_context.Noticias, "NoticiaID", "Descripcion", compartido.NoticiaID);
            return View(compartido);
        }

        // POST: Compartidoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CompartidoID,NoticiaID,Plataforma,FechaCompartido")] compartido compartido)
        {
            if (id != compartido.CompartidoID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(compartido);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!compartidoExists(compartido.CompartidoID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["NoticiaID"] = new SelectList(_context.Noticias, "NoticiaID", "Descripcion", compartido.NoticiaID);
            return View(compartido);
        }

        // GET: Compartidoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compartido = await _context.Compartidos
                .Include(c => c.Noticia)
                .FirstOrDefaultAsync(m => m.CompartidoID == id);
            if (compartido == null)
            {
                return NotFound();
            }

            return View(compartido);
        }

        // POST: Compartidoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var compartido = await _context.Compartidos.FindAsync(id);
            if (compartido != null)
            {
                _context.Compartidos.Remove(compartido);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool compartidoExists(int id)
        {
            return _context.Compartidos.Any(e => e.CompartidoID == id);
        }
    }
}
