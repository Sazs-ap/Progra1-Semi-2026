using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Controllers
{
    public class ViviendasController : Controller
    {
        private readonly MaferrerDbContext _context;

        public ViviendasController(MaferrerDbContext context)
        {
            _context = context;
        }

        // GET: Viviendas
        public async Task<IActionResult> Index()
        {
            var maferrerDbContext = _context.Viviendas.Include(v => v.IdHabitantesNavigation);
            return View(await maferrerDbContext.ToListAsync());
        }

        // GET: Viviendas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vivienda = await _context.Viviendas
                .Include(v => v.IdHabitantesNavigation)
                .FirstOrDefaultAsync(m => m.IdVivienda == id);
            if (vivienda == null)
            {
                return NotFound();
            }

            return View(vivienda);
        }

        // GET: Viviendas/Create
        public IActionResult Create()
        {
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre");
            return View();
        }

        // POST: Viviendas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdVivienda,NumeroCasa,Pasaje,Estado,CuotaMensual,IdHabitantes")] Vivienda vivienda)
        {
            if (true)
            {
                _context.Add(vivienda);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", vivienda.IdHabitantes);
            return View(vivienda);
        }

        // GET: Viviendas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vivienda = await _context.Viviendas.FindAsync(id);
            if (vivienda == null)
            {
                return NotFound();
            }
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", vivienda.IdHabitantes);
            return View(vivienda);
        }

        // POST: Viviendas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdVivienda,NumeroCasa,Pasaje,Estado,CuotaMensual,IdHabitantes")] Vivienda vivienda)
        {
            if (id != vivienda.IdVivienda)
            {
                return NotFound();
            }

            if (true)
            {
                try
                {
                    _context.Update(vivienda);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ViviendaExists(vivienda.IdVivienda))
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
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", vivienda.IdHabitantes);
            return View(vivienda);
        }

        // GET: Viviendas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vivienda = await _context.Viviendas
                .Include(v => v.IdHabitantesNavigation)
                .FirstOrDefaultAsync(m => m.IdVivienda == id);
            if (vivienda == null)
            {
                return NotFound();
            }

            return View(vivienda);
        }

        // POST: Viviendas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vivienda = await _context.Viviendas.FindAsync(id);
            if (vivienda != null)
            {
                _context.Viviendas.Remove(vivienda);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ViviendaExists(int id)
        {
            return _context.Viviendas.Any(e => e.IdVivienda == id);
        }
    }
}



