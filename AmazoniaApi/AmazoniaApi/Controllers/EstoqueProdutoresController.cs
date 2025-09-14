using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AmazoniaApi.Data;
using AmazoniaApi.Models;

namespace AmazoniaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstoqueProdutoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EstoqueProdutoresController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/EstoqueProdutores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstoqueProdutor>>> GetEstoquesProdutores()
        {
            return await _context.EstoquesProdutores.ToListAsync();
        }

        // GET: api/EstoqueProdutores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EstoqueProdutor>> GetEstoqueProdutor(int id)
        {
            var estoqueProdutor = await _context.EstoquesProdutores.FindAsync(id);

            if (estoqueProdutor == null)
            {
                return NotFound();
            }

            return estoqueProdutor;
        }

        // PUT: api/EstoqueProdutores/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEstoqueProdutor(int id, EstoqueProdutor estoqueProdutor)
        {
            if (id != estoqueProdutor.Id)
            {
                return BadRequest();
            }

            _context.Entry(estoqueProdutor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstoqueProdutorExists(id))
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

        // POST: api/EstoqueProdutores
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EstoqueProdutor>> PostEstoqueProdutor(EstoqueProdutor estoqueProdutor)
        {
            _context.EstoquesProdutores.Add(estoqueProdutor);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEstoqueProdutor", new { id = estoqueProdutor.Id }, estoqueProdutor);
        }

        // DELETE: api/EstoqueProdutores/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstoqueProdutor(int id)
        {
            var estoqueProdutor = await _context.EstoquesProdutores.FindAsync(id);
            if (estoqueProdutor == null)
            {
                return NotFound();
            }

            _context.EstoquesProdutores.Remove(estoqueProdutor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EstoqueProdutorExists(int id)
        {
            return _context.EstoquesProdutores.Any(e => e.Id == id);
        }
    }
}
