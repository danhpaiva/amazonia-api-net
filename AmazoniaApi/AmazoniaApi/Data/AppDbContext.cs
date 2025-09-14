using AmazoniaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AmazoniaApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<EstoqueProdutor> EstoquesProdutores { get; set; }
    public DbSet<ItemTransacao> ItensTransacoes { get; set; }
    public DbSet<Lote> Lotes { get; set; }
    public DbSet<Produtor> Produtores { get; set; }
    public DbSet<ProdutoSustentavel> ProdutosSustentaveis { get; set; }
    public DbSet<TransacaoVenda> TransacoesVendas { get; set; }

}
