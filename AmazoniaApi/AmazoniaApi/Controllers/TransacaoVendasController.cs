using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AmazoniaApi.Data;
using AmazoniaApi.Models;

namespace AmazoniaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransacaoVendasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransacaoVendasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/TransacaoVendas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransacaoVenda>>> GetTransacoesVendas()
        {
            return await _context.TransacoesVendas.ToListAsync();
        }

        // GET: api/TransacaoVendas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TransacaoVenda>> GetTransacaoVenda(int id)
        {
            var transacaoVenda = await _context.TransacoesVendas.FindAsync(id);

            if (transacaoVenda == null)
            {
                return NotFound();
            }

            return transacaoVenda;
        }

        // PUT: api/TransacaoVendas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransacaoVenda(int id, TransacaoVenda transacaoVenda)
        {
            if (id != transacaoVenda.Id)
            {
                return BadRequest();
            }

            _context.Entry(transacaoVenda).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransacaoVendaExists(id))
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

        // POST: api/TransacaoVendas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TransacaoVenda>> PostTransacaoVenda(TransacaoVenda transacaoVenda)
        {
            _context.TransacoesVendas.Add(transacaoVenda);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTransacaoVenda", new { id = transacaoVenda.Id }, transacaoVenda);
        }

        // DELETE: api/TransacaoVendas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransacaoVenda(int id)
        {
            var transacaoVenda = await _context.TransacoesVendas.FindAsync(id);
            if (transacaoVenda == null)
            {
                return NotFound();
            }

            _context.TransacoesVendas.Remove(transacaoVenda);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TransacaoVendaExists(int id)
        {
            return _context.TransacoesVendas.Any(e => e.Id == id);
        }
    }
}
