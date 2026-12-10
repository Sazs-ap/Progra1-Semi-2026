using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly MaferrerDbContext _context;

        public HomeController(MaferrerDbContext context)
        {
            _context = context;
        }

        private static bool EsEstadoSolvente(string? estado)
        {
            var valor = (estado ?? "").Trim().ToLowerInvariant();
            return valor == "solvente" || valor == "pagado";
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var culturaEs = new CultureInfo("es-ES");

            var aportaciones = await _context.Aportaciones.ToListAsync();
            var incidentes = await _context.Incidentes.ToListAsync();
            var visitantes = await _context.Visitantes.ToListAsync();

            var solventes = aportaciones.Where(a => EsEstadoSolvente(a.Estado)).ToList();
            var pendientes = aportaciones.Where(a => !EsEstadoSolvente(a.Estado)).ToList();

            var recaudadoMes = solventes
                .Where(a => a.Fecha.HasValue && a.Fecha.Value.Year == hoy.Year && a.Fecha.Value.Month == hoy.Month)
                .Sum(a => a.Monto);

            var incidentesAbiertos = incidentes.Count(i =>
            {
                var est = (i.Estado ?? "").Trim().ToLowerInvariant();
                return est == "pendiente" || est == "abierto" || est == "en proceso";
            });

            var visitasActivas = visitantes.Count(v => v.HoraSalida == null);

            var mesesLabels = new List<string>();
            var mesesValores = new List<decimal>();

            for (int i = 5; i >= 0; i--)
            {
                var mesRef = new DateTime(hoy.Year, hoy.Month, 1).AddMonths(-i);
                var nombreMes = culturaEs.DateTimeFormat.GetAbbreviatedMonthName(mesRef.Month);
                nombreMes = char.ToUpper(nombreMes[0]) + nombreMes.Substring(1).TrimEnd('.');

                var sumaMes = solventes
                    .Where(a => a.Fecha.HasValue && a.Fecha.Value.Year == mesRef.Year && a.Fecha.Value.Month == mesRef.Month)
                    .Sum(a => a.Monto);

                mesesLabels.Add(nombreMes);
                mesesValores.Add(sumaMes);
            }

            ViewBag.TotalHabitantes = await _context.Habitantes.OrderBy(h => h.Nombre).CountAsync();
            ViewBag.RecaudadoMes = recaudadoMes;
            ViewBag.AportacionesPendientes = pendientes.Count;
            ViewBag.AportacionesSolventes = solventes.Count;
            ViewBag.IncidentesAbiertos = incidentesAbiertos;
            ViewBag.VisitasActivas = visitasActivas;
            ViewBag.TotalVisitas = visitantes.Count;

            ViewBag.MesesLabels = mesesLabels;
            ViewBag.MesesValores = mesesValores;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}


