using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteka_Api.Data;
using Biblioteka_Api.Models;
using Biblioteka_Api.DTOs;

namespace Biblioteka_Api.Controllers
{
    [Route("authors")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AutorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AutorOdczyt>>> GetAutorzy()
        {
            var autorzy = await _context.Autorzy.ToListAsync();

            // Mapowanie na DTO Odczytu
            return autorzy.Select(a => new AutorOdczyt
            {
                Id = a.Id,
                Imie = a.Imie,
                Nazwisko = a.Nazwisko
            }).ToList();
        }

        // GET: api/authors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AutorOdczyt>> GetAutor(string id)
        {
            if (!int.TryParse(id, out int intId))
            {
                return NotFound();
            }
            var autor = await _context.Autorzy.FindAsync(intId);

            if (autor == null) return NotFound();

            return new AutorOdczyt
            {
                Id = autor.Id,
                Imie = autor.Imie,
                Nazwisko = autor.Nazwisko
            };
        }

        // POST: api/authors
        [HttpPost]
        public async Task<ActionResult<AutorOdczyt>> PostAutor(AutorDodaj dto)
        {
            var autor = new Autor
            {
                Imie = dto.Imie,
                Nazwisko = dto.Nazwisko
            };

            _context.Autorzy.Add(autor);
            await _context.SaveChangesAsync();

            // Tworzymy obiekt odczytu do zwrócenia (z nadanym Id)
            var autorOdczyt = new AutorOdczyt
            {
                Id = autor.Id,
                Imie = autor.Imie,
                Nazwisko = autor.Nazwisko
            };

            return CreatedAtAction(nameof(GetAutor), new { id = autor.Id }, autorOdczyt);
        }

        // PUT: api/authors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAutor(string id, AutorDodaj dto)
        {
            if (!int.TryParse(id, out int intId))
            {
                return NotFound();
            }
            var autor = await _context.Autorzy.FindAsync(intId);

            if (autor == null) return NotFound();

            // Aktualizacja danych
            autor.Imie = dto.Imie;
            autor.Nazwisko = dto.Nazwisko;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AutorExists(intId)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // DELETE: api/authors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAutor(string id)
        {
            if (!int.TryParse(id, out int intId))
            {
                return NotFound();
            }
            var autor = await _context.Autorzy.FindAsync(intId);
            if (autor == null) return NotFound();

            // UWAGA: Entity Framework automatycznie zajmie się relacjami 
            // lub wyrzuci błąd jeśli autor ma przypisane książki (zależnie od konfiguracji bazy).
            _context.Autorzy.Remove(autor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AutorExists(int id)
        {
            return _context.Autorzy.Any(e => e.Id == id);
        }
    }
}