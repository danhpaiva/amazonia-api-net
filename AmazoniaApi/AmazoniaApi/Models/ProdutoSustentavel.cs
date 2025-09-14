using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AmazoniaApi.Models
{
    public class ProdutoSustentavel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [StringLength(500)]
        public string Descricao { get; set; }

        [ForeignKey("Produtor")]
        public int OrigemProdutorId { get; set; }

        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }

        public decimal PrecoKg { get; set; }

        [StringLength(100)]
        public string CertificadoOrigem { get; set; }

        public DateTime DataCriacao { get; set; }

        public DateTime DataAtualizacao { get; set; }

        public bool Ativo { get; set; }
    }
}
