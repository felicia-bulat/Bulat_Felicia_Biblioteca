using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class BookEditViewModel
{
    public int ID { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = "";

    [Range(1, 10000)]
    public decimal Price { get; set; }

    public int? AuthorID { get; set; }

    public int? GenreID { get; set; }
}