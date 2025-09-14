using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using AmazoniaApi.Enum;

namespace AmazoniaApi.Models;

public class Lote
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("ProdutoSustentavel")]
    public int ProdutoId { get; set; }

    [ForeignKey("Produtor")]
    public int ProdutorId { get; set; }

    public DateTime DataColheitaColeta { get; set; }

    public decimal QuantidadeInicialKg { get; set; }

    [Required]
    [StringLength(50)]
    public string CodigoRastreabilidade { get; set; }

    public StatusLote Status { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateTime DataAtualizacao { get; set; }
}
