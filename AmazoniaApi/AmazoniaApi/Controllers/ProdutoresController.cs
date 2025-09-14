using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AmazoniaApi.Data;
using AmazoniaApi.Models;

namespace AmazoniaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Produtores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produtor>>> GetProdutores()
        {
            return await _context.Produtores.ToListAsync();
        }

        // GET: api/Produtores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Produtor>> GetProdutor(int id)
        {
            var produtor = await _context.Produtores.FindAsync(id);

            if (produtor == null)
            {
                return NotFound();
            }

            return produtor;
        }

        // PUT: api/Produtores/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProdutor(int id, Produtor produtor)
        {
            if (id != produtor.Id)
            {
                return BadRequest();
            }

            _context.Entry(produtor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProdutorExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Produtores
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Produtor>> PostProdutor(Produtor produtor)
        {
            _context.Produtores.Add(produtor);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProdutor", new { id = produtor.Id }, produtor);
        }

        // DELETE: api/Produtores/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProdutor(int id)
        {
            var produtor = await _context.Produtores.FindAsync(id);
            if (produtor == null)
            {
                return NotFound();
            }

            _context.Produtores.Remove(produtor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProdutorExists(int id)
        {
            return _context.Produtores.Any(e => e.Id == id);
        }
    }
}
