using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webapp.Models;

[Route("api/[controller]")]
[ApiController]
public class PeriodosController : ControllerBase
{
    private readonly MyDbContext _context;
    public PeriodosController(MyDbContext context)
    {
        _context = context;
    }

    // GET: api/Periodo
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Periodo>>> GetPeriodo()
    {
        return await _context.Periodos.ToListAsync();
    }

    // GET: api/Periodos/buscar
    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<Periodo>>> BuscarPeriodo([FromQuery] PeriodoBusquedaParametro parametros)
    {
        var consulta = _context.Periodos.AsQueryable();
        if (!string.IsNullOrEmpty(parametros.buscar))
        {
            consulta = consulta.Where(periodo => periodo.fecha.ToString().Contains(parametros.buscar));
        }
        if (!string.IsNullOrEmpty(parametros.buscar) && consulta.Count() <= 0)
        {
            consulta = _context.Periodos.AsQueryable();
            consulta = consulta.Where(periodo => periodo.periodo.Contains(parametros.buscar));
        }
        return await consulta.ToListAsync();
    }

    // GET: api/Periodo/5
    [HttpGet("{idperiodo}")]
    public async Task<ActionResult<Periodo>> GetPeriodo(int idperiodo)
    {
        var periodo = await _context.Periodos.FindAsync(idperiodo);

        if (periodo == null)
        {
            return NotFound();
        }

        return periodo;
    }

    // PUT: api/Periodo/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{idperiodo}")]
    public async Task<IActionResult> PutPeriodo(int? idperiodo, Periodo periodo)
    {
        if (idperiodo != periodo.idPeriodo)
        {
            return BadRequest();
        }

        _context.Entry(periodo).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PeriodoExists(idperiodo))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return CreatedAtAction("GetPeriodo", new { id = periodo.idPeriodo }, periodo);
    }

    // POST: api/Periodo
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Periodo>> PostPeriodo(Periodo periodo)
    {
        _context.Periodos.Add(periodo);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPeriodo", new { idperiodo = periodo.idPeriodo }, periodo);
    }

    // DELETE: api/Periodo/5
    [HttpDelete("{idperiodo}")]
    public async Task<IActionResult> DeletePeriodo(int? idperiodo)
    {
        var periodo = await _context.Periodos.FindAsync(idperiodo);
        if (periodo == null)
        {
            return NotFound();
        }

        _context.Periodos.Remove(periodo);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PeriodoExists(int? idperiodo)
    {
        return _context.Periodos.Any(e => e.idPeriodo == idperiodo);
    }
}
