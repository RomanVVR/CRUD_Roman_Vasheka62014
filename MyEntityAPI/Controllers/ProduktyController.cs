using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyEntityAPI.Data;
using MyEntityAPI.Models;

namespace MyEntityAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProduktyController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProduktyController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<IEnumerable<Produkt>> Get() => await _context.Produkty.OrderByDescending(p => p.Id).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Produkt>> Get(int id)
        {
            var produkt = await _context.Produkty.FindAsync(id);
            if (produkt == null) return NotFound(new { message = "Produkt nie znaleziony" });
            return produkt;
        }

        [HttpPost]
        public async Task<ActionResult<Produkt>> Post([FromBody] Produkt produkt)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            produkt.DataDodania = produkt.DataDodania == default ? DateTime.UtcNow : produkt.DataDodania;
            _context.Produkty.Add(produkt);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = produkt.Id }, produkt);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Produkt produkt)
        {
            if (id != produkt.Id) return BadRequest(new { message = "Id w URL różni się od id w ciele" });
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var exists = await _context.Produkty.AnyAsync(p => p.Id == id);
            if (!exists) return NotFound(new { message = "Produkt nie znaleziony" });

            _context.Entry(produkt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var produkt = await _context.Produkty.FindAsync(id);
            if (produkt == null) return NotFound(new { message = "Produkt nie znaleziony" });
            _context.Produkty.Remove(produkt);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
