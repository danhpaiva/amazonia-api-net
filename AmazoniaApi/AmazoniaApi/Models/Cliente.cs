using System.ComponentModel.DataAnnotations;

namespace AmazoniaApi.Models;

public class Cliente
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Nome { get; set; }
    [Required]
    public string Email { get; set; }
}
