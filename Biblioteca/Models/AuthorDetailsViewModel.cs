namespace Biblioteca.Models;

public class AuthorDetailsViewModel
{
    public int ID { get; set; }
    public string FullName { get; set; } = "";
    public int TotalOrders { get; set; }
    public string? TopBook { get; set; }
    public List<AuthorBookItem> Books { get; set; } = [];
}

public class AuthorBookItem
{
    public int ID { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public decimal Price { get; set; }
    public int Orders { get; set; }
}