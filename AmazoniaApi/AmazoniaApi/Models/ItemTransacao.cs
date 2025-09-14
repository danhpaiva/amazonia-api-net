using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AmazoniaApi.Models;

public class ItemTransacao
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("TransacaoVenda")]
    public int TransacaoId { get; set; }

    [ForeignKey("Lote")]
    public int LoteId { get; set; }
    public decimal QuantidadeKg { get; set; }

    public decimal PrecoUnitarioNoMomento { get; set; }
}
