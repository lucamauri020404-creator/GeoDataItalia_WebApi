using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GeoDataApiItalia.Models;

namespace GeoDataApiItalia.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComuniController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComuniController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/comuni
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comune>>> GetComuni(
            [FromQuery] string? cerca,
            [FromQuery] string? provincia,
            [FromQuery] string? regione)
        {
            var query = _context.Comuni.AsQueryable();

            // Filtro per nome
            if (!string.IsNullOrEmpty(cerca))
            {
                query = query.Where(c => c.Nome.Contains(cerca));
            }

            // Filtro per Provincia (es. MB)
            if (!string.IsNullOrEmpty(provincia))
            {
                query = query.Where(c => c.Provincia.ToUpper() == provincia.ToUpper());
            }

            // Filtro per Regione (es. Lombardia)
            if (!string.IsNullOrEmpty(regione))
            {
                query = query.Where(c => c.Regione.Contains(regione));
            }

            // Restituiamo i primi 100 risultati per performance
            return await query.Take(100).ToListAsync();
        }

        // GET: api/comuni/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Comune>> GetComune(int id)
        {
            var comune = await _context.Comuni.FindAsync(id);

            if (comune == null) return NotFound();

            return comune;
        }
    }
}