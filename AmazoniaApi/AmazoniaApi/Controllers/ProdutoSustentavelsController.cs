using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AmazoniaApi.Data;
using AmazoniaApi.Models;

namespace AmazoniaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoSustentavelsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutoSustentavelsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ProdutoSustentavels
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdutoSustentavel>>> GetProdutosSustentaveis()
        {
            return await _context.ProdutosSustentaveis.ToListAsync();
        }

        // GET: api/ProdutoSustentavels/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoSustentavel>> GetProdutoSustentavel(int id)
        {
            var produtoSustentavel = await _context.ProdutosSustentaveis.FindAsync(id);

            if (produtoSustentavel == null)
            {
                return NotFound();
            }

            return produtoSustentavel;
        }

        // PUT: api/ProdutoSustentavels/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProdutoSustentavel(int id, ProdutoSustentavel produtoSustentavel)
        {
            if (id != produtoSustentavel.Id)
            {
                return BadRequest();
            }

            _context.Entry(produtoSustentavel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProdutoSustentavelExists(id))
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

        // POST: api/ProdutoSustentavels
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ProdutoSustentavel>> PostProdutoSustentavel(ProdutoSustentavel produtoSustentavel)
        {
            _context.ProdutosSustentaveis.Add(produtoSustentavel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProdutoSustentavel", new { id = produtoSustentavel.Id }, produtoSustentavel);
        }

        // DELETE: api/ProdutoSustentavels/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProdutoSustentavel(int id)
        {
            var produtoSustentavel = await _context.ProdutosSustentaveis.FindAsync(id);
            if (produtoSustentavel == null)
            {
                return NotFound();
            }

            _context.ProdutosSustentaveis.Remove(produtoSustentavel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProdutoSustentavelExists(int id)
        {
            return _context.ProdutosSustentaveis.Any(e => e.Id == id);
        }
    }
}
