using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AmazoniaApi.Models;

public class EstoqueProdutor
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("ProdutoSustentavel")]
    public int ProdutoId { get; set; }

    [ForeignKey("Produtor")]
    public int ProdutorId { get; set; }

    public decimal QuantidadeKg { get; set; }

    public DateTime DataUltimaAtualizacao { get; set; }
}
