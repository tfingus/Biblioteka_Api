using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteka_Api.Data;
using Biblioteka_Api.Models;
using Biblioteka_Api.DTOs;

namespace Biblioteka_Api.Controllers
{
    [Route("books")]
    [ApiController]
    public class KsiazkaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KsiazkaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/books lub api/books?authorId=5
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KsiazkaOdczyt>>> GetKsiazki([FromQuery] int? authorId)
        {
            // Pobieramy książki z bazy i dołączamy dane autora (.Include)
            var query = _context.Ksiazki.Include(k => k.Autor).AsQueryable();

            // WYMAGANIE: Filtrowanie po authorId, jeśli podano w URL
            if (authorId.HasValue)
            {
                query = query.Where(k => k.AutorId == authorId.Value);
            }

            var ksiazki = await query.ToListAsync();

            // Mapujemy Modele na DTO
            return ksiazki.Select(k => new KsiazkaOdczyt
            {
                Id = k.Id,
                Tytul = k.Tytul,
                Rok = k.Rok,
                Autor = new AutorOdczyt // WYMAGANIE: Zwracamy pełny obiekt autora
                {
                    Id = k.Autor.Id,
                    Imie = k.Autor.Imie,
                    Nazwisko = k.Autor.Nazwisko
                }
            }).ToList();
        }

        // GET: api/books/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<KsiazkaOdczyt>> GetKsiazka(int id)
        {
            var ksiazka = await _context.Ksiazki
                .Include(k => k.Autor)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (ksiazka == null) return NotFound();

            return new KsiazkaOdczyt
            {
                Id = ksiazka.Id,
                Tytul = ksiazka.Tytul,
                Rok = ksiazka.Rok,
                Autor = new AutorOdczyt
                {
                    Id = ksiazka.Autor.Id,
                    Imie = ksiazka.Autor.Imie,
                    Nazwisko = ksiazka.Autor.Nazwisko
                }
            };
        }

        // PUT: api/books/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutKsiazka(int id, KsiazkaDodaj dto)
        {
            var ksiazka = await _context.Ksiazki.FindAsync(id);
            if (ksiazka == null) return NotFound();

            // Walidacja czy autor istnieje
            if (!await _context.Autorzy.AnyAsync(a => a.Id == dto.AutorId))
                return BadRequest("Podany AutorId nie istnieje.");

            ksiazka.Tytul = dto.Tytul;
            ksiazka.Rok = dto.Rok;
            ksiazka.AutorId = dto.AutorId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KsiazkaExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<KsiazkaOdczyt>> PostKsiazka(KsiazkaDodaj dto)
        {
            var autor = await _context.Autorzy.FindAsync(dto.AutorId);

            if (autor == null)
                return BadRequest("Podany AutorId nie istnieje.");

            var ksiazka = new Ksiazka
            {
                Tytul = dto.Tytul,
                Rok = dto.Rok,
                AutorId = dto.AutorId
            };

            _context.Ksiazki.Add(ksiazka);
            await _context.SaveChangesAsync();

            var wynikDto = new KsiazkaOdczyt
            {
                Id = ksiazka.Id,
                Tytul = ksiazka.Tytul,
                Rok = ksiazka.Rok,
                Autor = new AutorOdczyt
                {
                    Id = autor.Id,
                    Imie = autor.Imie,
                    Nazwisko = autor.Nazwisko
                }
            };

            return CreatedAtAction(nameof(GetKsiazka), new { id = ksiazka.Id }, wynikDto);
        }

        // DELETE: api/books/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteKsiazka(int id)
        {
            var ksiazka = await _context.Ksiazki.FindAsync(id);
            if (ksiazka == null) return NotFound();

            _context.Ksiazki.Remove(ksiazka);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool KsiazkaExists(int id)
        {
            return _context.Ksiazki.Any(e => e.Id == id);
        }
    }
}