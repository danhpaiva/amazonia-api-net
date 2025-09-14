using System.ComponentModel.DataAnnotations;

namespace AmazoniaApi.Models;

public class Produtor
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string NomeComunidade { get; set; }

    [Required]
    [StringLength(100)]
    public string Responsavel { get; set; }

    [StringLength(200)]
    public string LocalizacaoGeografica { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string ContatoEmail { get; set; }

    [StringLength(20)]
    public string ContatoTelefone { get; set; }

    [Required]
    [StringLength(50)]
    public string TipoProducao { get; set; }

    public DateTime DataAdesao { get; set; }

    public bool Ativo { get; set; }
}
