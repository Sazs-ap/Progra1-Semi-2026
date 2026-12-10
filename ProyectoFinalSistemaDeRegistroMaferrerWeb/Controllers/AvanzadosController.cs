using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Controllers
{
    [Authorize]
    public class AvanzadosController : Controller
    {
        private readonly MaferrerDbContext _context;
        public AvanzadosController(MaferrerDbContext context) => _context = context;

        public async Task<IActionResult> Expediente(int? idHabitante)
        {
            var residentes = await _context.Habitantes.OrderBy(h => h.Nombre).ToListAsync();
            int sel = idHabitante ?? (residentes.FirstOrDefault()?.IdHabitantes ?? 0);
            var exp = await _context.Habitantes
                .Include(h => h.Vivienda).Include(h => h.Vehiculos)
                .Include(h => h.Aportaciones).Include(h => h.Reservaciones).Include(h => h.Incidentes)
                .FirstOrDefaultAsync(h => h.IdHabitantes == sel);
            ViewBag.Residentes = new SelectList(residentes, "IdHabitantes", "Nombre", sel);
            ViewBag.IdSeleccionado = sel;
            return View(exp);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarEnExpediente(int idHabitante, string placa, string marca, string modelo, string color, string marbete, decimal montoCuota, string conceptoCuota)
        {
            if (idHabitante > 0 && !string.IsNullOrWhiteSpace(placa) && !string.IsNullOrWhiteSpace(conceptoCuota))
            {
                _context.Vehiculos.Add(new Vehiculo { IdHabitantes = idHabitante, Placa = placa.ToUpper(), Marca = marca, Modelo = modelo, Color = color, Marbete = marbete });
                _context.Aportaciones.Add(new Aportacione { IdHabitantes = idHabitante, Fecha = DateOnly.FromDateTime(DateTime.Today), Concepto = conceptoCuota, Monto = montoCuota, NumComprobante = $"EXP-{DateTime.Now:HHmmss}", Estado = "Solvente" });
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Vehículo y aportación vinculados al expediente.";
            }
            return RedirectToAction(nameof(Expediente), new { idHabitante });
        }
        public async Task<IActionResult> Seguridad(int? idHabitante)
        {
            var residentes = await _context.Habitantes.Include(h => h.Vivienda).Include(h => h.Visitantes).Include(h => h.Incidentes).OrderBy(h => h.Nombre).ToListAsync();
            ViewBag.Residentes = new SelectList(residentes, "IdHabitantes", "Nombre", idHabitante);
            ViewBag.UltimasVisitas = await _context.Visitantes.Include(v => v.IdHabitantesNavigation).OrderByDescending(v => v.Id).Take(6).ToListAsync();
            ViewBag.UltimosIncidentes = await _context.Incidentes.Include(i => i.IdHabitantesNavigation).OrderByDescending(i => i.Id).Take(6).ToListAsync();
            return View(residentes);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarOperativoSeguridad(int idHabitante, string nombreVisitante, string motivoVisita, bool reportarIncidente, string? tipoIncidente, string? descripcionIncidente)
        {
            var viv = await _context.Viviendas.FirstOrDefaultAsync(v => v.IdHabitantes == idHabitante);
            if (idHabitante > 0 && !string.IsNullOrWhiteSpace(nombreVisitante))
            {
                _context.Visitantes.Add(new Visitante { IdHabitantes = idHabitante, NombreVisitante = nombreVisitante, NumeroCasa = viv?.NumeroCasa ?? "S/N", Motivo = motivoVisita, HoraEntrada = DateTime.Now });
                if (reportarIncidente && !string.IsNullOrWhiteSpace(tipoIncidente))
                    _context.Incidentes.Add(new Incidente { IdHabitantes = idHabitante, Fecha = DateOnly.FromDateTime(DateTime.Today), Tipo = tipoIncidente, Lugar = viv != null ? $"{viv.Pasaje}, Casa {viv.NumeroCasa}" : "Acceso", Descripcion = descripcionIncidente ?? $"Novedad con visita {nombreVisitante}", Estado = "Pendiente" });
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Operativo de seguridad registrado cruzando 4 tablas.";
            }
            return RedirectToAction(nameof(Seguridad), new { idHabitante });
        }

        public async Task<IActionResult> Patrimonio(int? idHabitante)
        {
            var residentes = await _context.Habitantes.Include(h => h.Vivienda).Include(h => h.Aportaciones).Include(h => h.Reservaciones).OrderBy(h => h.Nombre).ToListAsync();
            ViewBag.Residentes = new SelectList(residentes, "IdHabitantes", "Nombre", idHabitante);
            ViewBag.Reservaciones = await _context.Reservaciones.Include(r => r.IdHabitantesNavigation).OrderByDescending(r => r.FechaEvento).Take(8).ToListAsync();
            return View(residentes);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarReservaPatrimonial(int idHabitante, string areaComun, DateOnly fechaEvento, string horaInicio, string horaFin, bool abonarCuota, decimal montoAbono)
        {
            if (idHabitante > 0 && !string.IsNullOrWhiteSpace(areaComun))
            {
                if (abonarCuota && montoAbono > 0)
                    _context.Aportaciones.Add(new Aportacione { IdHabitantes = idHabitante, Fecha = DateOnly.FromDateTime(DateTime.Today), Concepto = $"Cuota / Reserva {areaComun}", Monto = montoAbono, NumComprobante = $"RES-{DateTime.Now:HHmmss}", Estado = "Solvente" });
                bool deuda = await _context.Aportaciones.AnyAsync(a => a.IdHabitantes == idHabitante && a.Estado != "Solvente" && a.Estado != "Pagado");
                _context.Reservaciones.Add(new Reservacione { IdHabitantes = idHabitante, AreaComun = areaComun, FechaEvento = fechaEvento, HoraInicio = horaInicio, HoraFin = horaFin, Estado = (deuda && !abonarCuota) ? "Pendiente" : "Confirmada" });
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Reservación registrada con validación patrimonial multi-tabla.";
            }
            return RedirectToAction(nameof(Patrimonio), new { idHabitante });
        }
    }
}
