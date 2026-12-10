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
    public class ReservacionesController : Controller
    {
        private readonly MaferrerDbContext _context;

        public ReservacionesController(MaferrerDbContext context)
        {
            _context = context;
        }

        // GET: Reservaciones
        public async Task<IActionResult> Index()
        {
            var maferrerDbContext = _context.Reservaciones.Include(r => r.IdHabitantesNavigation);
            return View(await maferrerDbContext.ToListAsync());
        }

        // GET: Reservaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacione = await _context.Reservaciones
                .Include(r => r.IdHabitantesNavigation)
                .FirstOrDefaultAsync(m => m.IdReservacion == id);
            if (reservacione == null)
            {
                return NotFound();
            }

            return View(reservacione);
        }

        // GET: Reservaciones/Create
        public IActionResult Create()
        {
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre");
            return View();
        }

        // POST: Reservaciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdReservacion,AreaComun,FechaEvento,HoraInicio,HoraFin,Estado,IdHabitantes")] Reservacione reservacione)
        {
            if (true)
            {
                _context.Add(reservacione);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", reservacione.IdHabitantes);
            return View(reservacione);
        }

        // GET: Reservaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacione = await _context.Reservaciones.FindAsync(id);
            if (reservacione == null)
            {
                return NotFound();
            }
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", reservacione.IdHabitantes);
            return View(reservacione);
        }

        // POST: Reservaciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdReservacion,AreaComun,FechaEvento,HoraInicio,HoraFin,Estado,IdHabitantes")] Reservacione reservacione)
        {
            if (id != reservacione.IdReservacion)
            {
                return NotFound();
            }

            if (true)
            {
                try
                {
                    _context.Update(reservacione);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservacioneExists(reservacione.IdReservacion))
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
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", reservacione.IdHabitantes);
            return View(reservacione);
        }

        // GET: Reservaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacione = await _context.Reservaciones
                .Include(r => r.IdHabitantesNavigation)
                .FirstOrDefaultAsync(m => m.IdReservacion == id);
            if (reservacione == null)
            {
                return NotFound();
            }

            return View(reservacione);
        }

        // POST: Reservaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservacione = await _context.Reservaciones.FindAsync(id);
            if (reservacione != null)
            {
                _context.Reservaciones.Remove(reservacione);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservacioneExists(int id)
        {
            return _context.Reservaciones.Any(e => e.IdReservacion == id);
        }
    }
}



