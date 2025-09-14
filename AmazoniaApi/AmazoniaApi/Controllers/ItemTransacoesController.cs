using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AmazoniaApi.Data;
using AmazoniaApi.Models;

namespace AmazoniaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemTransacoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemTransacoesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ItemTransacoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemTransacao>>> GetItensTransacoes()
        {
            return await _context.ItensTransacoes.ToListAsync();
        }

        // GET: api/ItemTransacoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemTransacao>> GetItemTransacao(int id)
        {
            var itemTransacao = await _context.ItensTransacoes.FindAsync(id);

            if (itemTransacao == null)
            {
                return NotFound();
            }

            return itemTransacao;
        }

        // PUT: api/ItemTransacoes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutItemTransacao(int id, ItemTransacao itemTransacao)
        {
            if (id != itemTransacao.Id)
            {
                return BadRequest();
            }

            _context.Entry(itemTransacao).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemTransacaoExists(id))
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

        // POST: api/ItemTransacoes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ItemTransacao>> PostItemTransacao(ItemTransacao itemTransacao)
        {
            _context.ItensTransacoes.Add(itemTransacao);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetItemTransacao", new { id = itemTransacao.Id }, itemTransacao);
        }

        // DELETE: api/ItemTransacoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItemTransacao(int id)
        {
            var itemTransacao = await _context.ItensTransacoes.FindAsync(id);
            if (itemTransacao == null)
            {
                return NotFound();
            }

            _context.ItensTransacoes.Remove(itemTransacao);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ItemTransacaoExists(int id)
        {
            return _context.ItensTransacoes.Any(e => e.Id == id);
        }
    }
}
