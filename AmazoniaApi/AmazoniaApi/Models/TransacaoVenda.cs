using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using AmazoniaApi.Enum;

namespace AmazoniaApi.Models;

public class TransacaoVenda
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Cliente")]
    public int ClienteId { get; set; }

    public decimal ValorTotal { get; set; }

    public StatusPagamento StatusPagamento { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateTime? DataEntregaPrevista { get; set; }

    public DateTime? DataEntregaRealizada { get; set; }
}
