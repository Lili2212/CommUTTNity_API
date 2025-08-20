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
    public class Terminos_CondicionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public Terminos_CondicionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Terminos_Condiciones
        public async Task<IActionResult> Index()
        {
            return View(await _context.TerminosCondiciones.ToListAsync());
        }

        // GET: Terminos_Condiciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tterminos_Condiciones = await _context.TerminosCondiciones
                .FirstOrDefaultAsync(m => m.TerminoID == id);
            if (tterminos_Condiciones == null)
            {
                return NotFound();
            }

            return View(tterminos_Condiciones);
        }

        // GET: Terminos_Condiciones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Terminos_Condiciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TerminoID,Contenido,FechaActualizacion")] Tterminos_Condiciones tterminos_Condiciones)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tterminos_Condiciones);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tterminos_Condiciones);
        }

        // GET: Terminos_Condiciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tterminos_Condiciones = await _context.TerminosCondiciones.FindAsync(id);
            if (tterminos_Condiciones == null)
            {
                return NotFound();
            }
            return View(tterminos_Condiciones);
        }

        // POST: Terminos_Condiciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TerminoID,Contenido,FechaActualizacion")] Tterminos_Condiciones tterminos_Condiciones)
        {
            if (id != tterminos_Condiciones.TerminoID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tterminos_Condiciones);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Tterminos_CondicionesExists(tterminos_Condiciones.TerminoID))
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
            return View(tterminos_Condiciones);
        }

        // GET: Terminos_Condiciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tterminos_Condiciones = await _context.TerminosCondiciones
                .FirstOrDefaultAsync(m => m.TerminoID == id);
            if (tterminos_Condiciones == null)
            {
                return NotFound();
            }

            return View(tterminos_Condiciones);
        }

        // POST: Terminos_Condiciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tterminos_Condiciones = await _context.TerminosCondiciones.FindAsync(id);
            if (tterminos_Condiciones != null)
            {
                _context.TerminosCondiciones.Remove(tterminos_Condiciones);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Tterminos_CondicionesExists(int id)
        {
            return _context.TerminosCondiciones.Any(e => e.TerminoID == id);
        }
    }
}
