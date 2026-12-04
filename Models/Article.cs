using System.ComponentModel.DataAnnotations;

namespace Desktop.Models;

public class Article
{
    public int Id { get; set; }

    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Designation { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Unite { get; set; } = string.Empty;

    public decimal PrixAchat { get; set; }

    public decimal PrixVente { get; set; }

    public int Quantite { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.Now;
}
