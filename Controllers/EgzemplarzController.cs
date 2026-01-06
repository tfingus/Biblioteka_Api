using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteka_Api.Data;
using Biblioteka_Api.Models;
using Biblioteka_Api.DTOs;

namespace Biblioteka_Api.Controllers
{
    [Route("copies")]

    [ApiController]
    public class EgzemplarzController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EgzemplarzController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/copies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EgzemplarzOdczyt>>> GetEgzemplarze()
        {
            var egzemplarze = await _context.Egzemplarze.ToListAsync();

            return egzemplarze.Select(e => new EgzemplarzOdczyt
            {
                Id = e.Id,
                NumerIdentyfikacyjny = e.NumerIdentyfikacyjny,
                KsiazkaId = e.KsiazkaId
            }).ToList();
        }

        // GET: api/copies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EgzemplarzOdczyt>> GetEgzemplarz(int id)
        {
            var egzemplarz = await _context.Egzemplarze.FindAsync(id);

            if (egzemplarz == null) return NotFound();

            return new EgzemplarzOdczyt
            {
                Id = egzemplarz.Id,
                NumerIdentyfikacyjny = egzemplarz.NumerIdentyfikacyjny,
                KsiazkaId = egzemplarz.KsiazkaId
            };
        }

        // POST: api/copies
        [HttpPost]
        public async Task<ActionResult<EgzemplarzOdczyt>> PostEgzemplarz(EgzemplarzDodaj dto)
        {
            // Sprawdzenie czy książka istnieje
            if (!await _context.Ksiazki.AnyAsync(k => k.Id == dto.KsiazkaId))
                return BadRequest("Książka o podanym Id nie istnieje.");

            var egzemplarz = new Egzemplarz
            {
                NumerIdentyfikacyjny = dto.NumerIdentyfikacyjny,
                KsiazkaId = dto.KsiazkaId
            };

            _context.Egzemplarze.Add(egzemplarz);
            await _context.SaveChangesAsync();

            var odczyt = new EgzemplarzOdczyt
            {
                Id = egzemplarz.Id,
                NumerIdentyfikacyjny = egzemplarz.NumerIdentyfikacyjny,
                KsiazkaId = egzemplarz.KsiazkaId
            };

            return CreatedAtAction(nameof(GetEgzemplarz), new { id = egzemplarz.Id }, odczyt);
        }

        // PUT: api/copies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEgzemplarz(int id, EgzemplarzUpdate dto)
        {
            // Zgodnie z dobrą praktyką sprawdzamy czy ID w URL zgadza się z ID w Body
            if (id != dto.Id) return BadRequest("ID w adresie URL i w body muszą być zgodne.");

            var egzemplarz = await _context.Egzemplarze.FindAsync(id);
            if (egzemplarz == null) return NotFound();

            // Sprawdzenie czy nowa książka istnieje
            if (!await _context.Ksiazki.AnyAsync(k => k.Id == dto.KsiazkaId))
                return BadRequest("Podana książka nie istnieje.");

            egzemplarz.NumerIdentyfikacyjny = dto.NumerIdentyfikacyjny;
            egzemplarz.KsiazkaId = dto.KsiazkaId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Egzemplarze.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // DELETE: api/copies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEgzemplarz(int id)
        {
            var egzemplarz = await _context.Egzemplarze.FindAsync(id);
            if (egzemplarz == null) return NotFound();

            _context.Egzemplarze.Remove(egzemplarz);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}