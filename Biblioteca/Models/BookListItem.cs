namespace Biblioteca.Models;

public record BookListItem(
    int ID,
    string Title,
    string Author,
    string Genre,
    int Year,
    decimal Price,
    int OrdersCount
);