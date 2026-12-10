using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly MaferrerDbContext _context;

        public ReportesController(MaferrerDbContext context)
        {
            _context = context;
        }

        private static bool EsEstadoSolvente(string? estado)
        {
            var valor = (estado ?? "").Trim().ToLowerInvariant();
            return valor == "solvente" || valor == "pagado";
        }

        public async Task<IActionResult> Index(string tipo = "habitantes")
        {
            ViewBag.Tipo = tipo;
            var hoy = DateTime.Today;

            switch (tipo)
            {
                case "aportaciones_mes":
                    var mesNombre = new CultureInfo("es-ES").DateTimeFormat.GetMonthName(hoy.Month);
                    mesNombre = char.ToUpper(mesNombre[0]) + mesNombre.Substring(1);
                    ViewBag.Titulo = $"Aportaciones de {mesNombre} {hoy.Year}";

                    var aportacionesCandidatas = await _context.Aportaciones
                        .Include(a => a.IdHabitantesNavigation)
                        .Where(a => a.Fecha.HasValue
                                 && a.Fecha.Value.Year == hoy.Year
                                 && a.Fecha.Value.Month == hoy.Month)
                        .ToListAsync();

                    var aportaciones = aportacionesCandidatas
                        .Where(a => EsEstadoSolvente(a.Estado))
                        .OrderBy(a => a.Fecha)
                        .ThenBy(a => a.IdHabitantesNavigation?.Nombre)
                        .ToList();

                    ViewBag.Resumen = $"Aportaciones: {aportaciones.Count}   |   Total recaudado: {aportaciones.Sum(a => a.Monto):C2}";
                    return View(aportaciones);

                case "solventes_pendientes":
                    ViewBag.Titulo = "Habitantes solventes y pendientes";
                    var habitantesConPagos = await _context.Habitantes.OrderBy(h => h.Nombre)
                        .Include(h => h.Aportaciones)
                        .ToListAsync();

                    var estadoPagos = habitantesConPagos
                        .Select(h => new
                        {
                            Nombre = h.Nombre,
                            Casa = h.Codigo,
                            PagosPendientes = h.Aportaciones.Count(a => !EsEstadoSolvente(a.Estado)),
                            MontoAdeudado = h.Aportaciones.Where(a => !EsEstadoSolvente(a.Estado)).Sum(a => a.Monto),
                            Estado = h.Aportaciones.Any(a => !EsEstadoSolvente(a.Estado)) ? "Pendiente" : "Solvente"
                        })
                        .OrderByDescending(x => x.PagosPendientes)
                        .ThenBy(x => x.Nombre)
                        .ToList();

                    int cantPend = estadoPagos.Count(x => x.Estado == "Pendiente");
                    decimal totalDeuda = estadoPagos.Sum(x => x.MontoAdeudado);
                    ViewBag.Resumen = $"Solventes: {estadoPagos.Count - cantPend}   |   Pendientes: {cantPend}   |   Total adeudado: {totalDeuda:C2}";
                    return View(estadoPagos);

                case "visitas":
                    ViewBag.Titulo = "Registro de visitas";
                    var visitas = await _context.Visitantes
                        .Include(v => v.IdHabitantesNavigation)
                        .OrderByDescending(v => v.Id)
                        .ToListAsync();

                    ViewBag.Resumen = $"Total de visitas registradas: {visitas.Count}";
                    return View(visitas);

                case "incidentes":
                    ViewBag.Titulo = "Registro de incidentes";
                    var incidentes = await _context.Incidentes
                        .Include(i => i.IdHabitantesNavigation)
                        .OrderByDescending(i => i.Id)
                        .ToListAsync();

                    int abiertos = incidentes.Count(i =>
                        string.Equals(i.Estado, "Pendiente", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(i.Estado, "Abierto", StringComparison.OrdinalIgnoreCase));
                    ViewBag.Resumen = $"Total de incidentes: {incidentes.Count}   |   Pendientes/Abiertos: {abiertos}";
                    return View(incidentes);

                case "viviendas":
                    ViewBag.Titulo = "Catálogo de viviendas";
                    var viviendas = await _context.Viviendas.Include(v => v.IdHabitantesNavigation).OrderBy(v => v.NumeroCasa).ToListAsync();
                    ViewBag.Resumen = $"Total de viviendas: {viviendas.Count}   |   Habitadas: {viviendas.Count(v => v.Estado == "Habitada")}";
                    return View(viviendas);

                case "vehiculos":
                    ViewBag.Titulo = "Registro de vehículos y marbetes";
                    var vehiculos = await _context.Vehiculos.Include(v => v.IdHabitantesNavigation).OrderBy(v => v.Placa).ToListAsync();
                    ViewBag.Resumen = $"Total de vehículos autorizados: {vehiculos.Count}";
                    return View(vehiculos);

                case "reservaciones":
                    ViewBag.Titulo = "Agenda de áreas comunes";
                    var reservaciones = await _context.Reservaciones.Include(r => r.IdHabitantesNavigation).OrderByDescending(r => r.FechaEvento).ToListAsync();
                    ViewBag.Resumen = $"Total de reservaciones: {reservaciones.Count}   |   Confirmadas: {reservaciones.Count(r => r.Estado == "Confirmada")}";
                    return View(reservaciones);

                case "auditoria_integral":
                    ViewBag.Titulo = "Auditoría Integral Consolidada (Multi-Tabla)";
                    var listaAudit = await _context.Habitantes
                        .Include(h => h.Vivienda)
                        .Include(h => h.Vehiculos)
                        .Include(h => h.Aportaciones)
                        .Include(h => h.Incidentes)
                        .OrderBy(h => h.Codigo.Length).ThenBy(h => h.Codigo)
                        .ToListAsync();
                    var resumenAudit = listaAudit.Select(h => new
                    {
                        Codigo = h.Codigo,
                        Nombre = h.Nombre,
                        Vivienda = h.Vivienda.FirstOrDefault()?.NumeroCasa ?? "Sin casa",
                        Vehiculos = h.Vehiculos.Count,
                        TotalPagado = h.Aportaciones.Where(a => EsEstadoSolvente(a.Estado)).Sum(a => a.Monto),
                        Incidentes = h.Incidentes.Count
                    }).ToList();
                    ViewBag.Resumen = $"Residentes auditados: {resumenAudit.Count}   |   Recaudación acumulada: {resumenAudit.Sum(x => x.TotalPagado):C2}";
                    return View(resumenAudit);

                case "avisos":
                    ViewBag.Titulo = "Historial de avisos y comunicados";
                    var avisos = await _context.Avisos.OrderByDescending(a => a.FechaPublicacion).ToListAsync();
                    ViewBag.Resumen = $"Total de comunicados publicados: {avisos.Count}";
                    return View(avisos);

                default:
                    ViewBag.Tipo = "habitantes";
                    ViewBag.Titulo = "Lista de habitantes";
                    var habitantes = await _context.Habitantes
                        .OrderBy(h => h.Codigo.Length).ThenBy(h => h.Codigo)
                        .ToListAsync();

                    ViewBag.Resumen = $"Total de habitantes: {habitantes.Count}";
                    return View(habitantes);
            }
        }
    }
}




