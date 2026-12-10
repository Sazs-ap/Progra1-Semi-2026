using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Controllers
{
    [Authorize]
    public class AportacionesController : Controller
    {
        private readonly MaferrerDbContext _context;

        public AportacionesController(MaferrerDbContext context)
        {
            _context = context;
        }

        private static bool EsEstadoSolvente(string? estado)
        {
            var valor = (estado ?? "").Trim().ToLowerInvariant();
            return valor == "pagado" || valor == "solvente";
        }

        private static bool TryParseMontoFlexible(string? rawValue, decimal fallback, out decimal monto)
        {
            monto = fallback;
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return false;
            }

            var limpio = rawValue.Replace("$", "").Trim();
            if (decimal.TryParse(limpio, NumberStyles.Number, new CultureInfo("es-SV"), out monto) ||
                decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, out monto))
            {
                return monto >= 0;
            }

            return false;
        }

        // GET: Aportaciones
        public async Task<IActionResult> Index(string? buscar)
        {
            ViewData["Buscar"] = buscar;

            var todas = await _context.Aportaciones
                .Include(a => a.IdHabitantesNavigation)
                .OrderByDescending(a => a.IdAportacion)
                .ToListAsync();

            var filtradas = todas;
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var b = buscar.Trim().ToLowerInvariant();
                filtradas = todas.Where(a =>
                    (!string.IsNullOrEmpty(a.Concepto) && a.Concepto.ToLowerInvariant().Contains(b)) ||
                    (!string.IsNullOrEmpty(a.Estado) && a.Estado.ToLowerInvariant().Contains(b)) ||
                    (!string.IsNullOrEmpty(a.NumComprobante) && a.NumComprobante.ToLowerInvariant().Contains(b)) ||
                    (a.IdHabitantesNavigation != null && !string.IsNullOrEmpty(a.IdHabitantesNavigation.Nombre) && a.IdHabitantesNavigation.Nombre.ToLowerInvariant().Contains(b))
                ).ToList();
            }

            var solventes = filtradas.Where(a => EsEstadoSolvente(a.Estado)).ToList();
            var pendientes = filtradas.Where(a => !EsEstadoSolvente(a.Estado)).ToList();

            ViewBag.TotalRecaudado = solventes.Sum(a => a.Monto);
            ViewBag.AportacionesSolventes = solventes.Count;
            ViewBag.AportacionesPendientes = pendientes.Count;

            return View(filtradas);
        }

        // POST: Aportaciones/AlternarEstado/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarEstado(int id, string? buscar)
        {
            var aportacione = await _context.Aportaciones.FindAsync(id);
            if (aportacione == null)
            {
                return NotFound();
            }

            aportacione.Estado = EsEstadoSolvente(aportacione.Estado) ? "Pendiente" : "Pagado";
            _context.Update(aportacione);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { buscar });
        }

        // GET: Aportaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aportacione = await _context.Aportaciones
                .Include(a => a.IdHabitantesNavigation)
                .FirstOrDefaultAsync(m => m.IdAportacion == id);
            if (aportacione == null)
            {
                return NotFound();
            }

            return View(aportacione);
        }

        // GET: Aportaciones/Create
        public IActionResult Create()
        {
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre");
            return View();
        }

        // POST: Aportaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAportacion,IdHabitantes,Fecha,Concepto,Monto,NumComprobante,Estado")] Aportacione aportacione)
        {
            var montoFormRaw = Request.Form["Monto"].FirstOrDefault();
            if (TryParseMontoFlexible(montoFormRaw, aportacione.Monto, out var montoParseado))
            {
                aportacione.Monto = montoParseado;
                ModelState.Remove(nameof(aportacione.Monto));
            }

            ModelState.Remove(nameof(aportacione.IdHabitantesNavigation));

            if (aportacione.Monto < 0)
            {
                ModelState.AddModelError(nameof(aportacione.Monto), "El monto no puede ser negativo.");
            }

            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(aportacione.Estado))
                {
                    aportacione.Estado = "Pendiente";
                }
                else
                {
                    aportacione.Estado = aportacione.Estado.Trim();
                }

                _context.Add(aportacione);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", aportacione.IdHabitantes);
            return View(aportacione);
        }

        // GET: Aportaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aportacione = await _context.Aportaciones
                .Include(a => a.IdHabitantesNavigation)
                .FirstOrDefaultAsync(a => a.IdAportacion == id);

            if (aportacione == null)
            {
                return NotFound();
            }
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", aportacione.IdHabitantes);
            return View(aportacione);
        }

        // POST: Aportaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAportacion,IdHabitantes,Fecha,Concepto,Monto,NumComprobante,Estado")] Aportacione aportacione)
        {
            if (id != aportacione.IdAportacion)
            {
                return NotFound();
            }

            var existente = await _context.Aportaciones.FirstOrDefaultAsync(a => a.IdAportacion == id);
            if (existente == null)
            {
                return NotFound();
            }

            var montoFormRaw = Request.Form["Monto"].FirstOrDefault();
            if (TryParseMontoFlexible(montoFormRaw, aportacione.Monto, out var montoParseado))
            {
                aportacione.Monto = montoParseado;
                ModelState.Remove(nameof(aportacione.Monto));
            }

            ModelState.Remove(nameof(aportacione.IdHabitantesNavigation));

            if (aportacione.Monto < 0)
            {
                ModelState.AddModelError(nameof(aportacione.Monto), "El monto no puede ser negativo.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    existente.IdHabitantes = aportacione.IdHabitantes;
                    existente.Fecha = aportacione.Fecha;
                    existente.Concepto = aportacione.Concepto;
                    existente.Monto = aportacione.Monto;
                    existente.NumComprobante = aportacione.NumComprobante;
                    existente.Estado = string.IsNullOrWhiteSpace(aportacione.Estado) ? "Pendiente" : aportacione.Estado.Trim();

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AportacioneExists(aportacione.IdAportacion))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["IdHabitantes"] = new SelectList(_context.Habitantes.OrderBy(h => h.Nombre), "IdHabitantes", "Nombre", aportacione.IdHabitantes);
            return View(aportacione);
        }

        // GET: Aportaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aportacione = await _context.Aportaciones
                .Include(a => a.IdHabitantesNavigation)
                .FirstOrDefaultAsync(m => m.IdAportacion == id);
            if (aportacione == null)
            {
                return NotFound();
            }

            return View(aportacione);
        }

        // POST: Aportaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aportacione = await _context.Aportaciones.FindAsync(id);
            if (aportacione != null)
            {
                _context.Aportaciones.Remove(aportacione);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AportacioneExists(int id)
        {
            return _context.Aportaciones.Any(e => e.IdAportacion == id);
        }
    }
}


