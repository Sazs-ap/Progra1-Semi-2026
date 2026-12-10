using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Controllers
{
    [Authorize]
    public class HabitantesController : Controller
    {
        private readonly MaferrerDbContext _context;

        public HabitantesController(MaferrerDbContext context)
        {
            _context = context;
        }

        private async Task<string> GenerarSiguienteCodigoAsync()
        {
            var codigos = await _context.Habitantes.OrderBy(h => h.Nombre).Select(h => h.Codigo).ToListAsync();
            int maxNum = 0;
            foreach (var c in codigos)
            {
                if (!string.IsNullOrWhiteSpace(c) && c.StartsWith("H", StringComparison.OrdinalIgnoreCase) && int.TryParse(c.Substring(1), out int num))
                {
                    if (num > maxNum) maxNum = num;
                }
            }
            return $"H{(maxNum + 1):D3}";
        }

        public async Task<IActionResult> Index(string? buscar)
        {
            ViewData["Buscar"] = buscar;
            var query = _context.Habitantes.OrderBy(h => h.Nombre).AsQueryable();
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                query = query.Where(h => h.Nombre.Contains(buscar) || h.Codigo.Contains(buscar) || (h.Direccion != null && h.Direccion.Contains(buscar)) || (h.Telefono != null && h.Telefono.Contains(buscar)));
            }
            return View(await query.OrderBy(h => h.Codigo.Length).ThenBy(h => h.Codigo).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var habitante = await _context.Habitantes.OrderBy(h => h.Nombre).FirstOrDefaultAsync(m => m.IdHabitantes == id);
            if (habitante == null) return NotFound();
            return View(habitante);
        }

        public async Task<IActionResult> Create()
        {
            var modelo = new Habitante { Codigo = await GenerarSiguienteCodigoAsync() };
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Habitante habitante)
        {
            string correlativoEsperado = await GenerarSiguienteCodigoAsync();
            if (!string.Equals(habitante.Codigo, correlativoEsperado, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("Codigo", $"Solo se permite el código correlativo {correlativoEsperado}.");
                habitante.Codigo = correlativoEsperado;
            }

            if (ModelState.IsValid)
            {
                habitante.Codigo = correlativoEsperado;
                _context.Add(habitante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(habitante);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var habitante = await _context.Habitantes.FindAsync(id);
            if (habitante == null) return NotFound();
            return View(habitante);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Habitante habitante)
        {
            if (id != habitante.IdHabitantes) return NotFound();

            var original = await _context.Habitantes.OrderBy(h => h.Nombre).AsNoTracking().FirstOrDefaultAsync(h => h.IdHabitantes == id);
            if (original == null) return NotFound();
            habitante.Codigo = original.Codigo;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(habitante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HabitanteExists(habitante.IdHabitantes)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(habitante);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var habitante = await _context.Habitantes.OrderBy(h => h.Nombre).FirstOrDefaultAsync(m => m.IdHabitantes == id);
            if (habitante == null) return NotFound();
            return View(habitante);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var habitante = await _context.Habitantes.FindAsync(id);
            if (habitante != null) _context.Habitantes.Remove(habitante);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HabitanteExists(int id) => _context.Habitantes.OrderBy(h => h.Nombre).Any(e => e.IdHabitantes == id);
    }
}



