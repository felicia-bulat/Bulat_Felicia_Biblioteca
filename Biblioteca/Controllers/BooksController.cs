using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Models;
using Biblioteca.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.ML;
public class BooksController : Controller
{
    private readonly LibraryContext _context;
    private readonly ILogger<BooksController> _logger;

    public BooksController(
        LibraryContext context,
        ILogger<BooksController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: BOOKS
    public async Task<IActionResult> Index(
    string? search,
    decimal? minPrice,
    decimal? maxPrice,
    string sort = "year_desc",
    int page = 1)
    {
        var query = _context.Book.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b =>
                b.Title.Contains(search) ||
                (b.Author != null &&
                 (b.Author.FirstName + " " + b.Author.LastName)
                     .Contains(search)));
        }

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        query = sort switch
        {
            "title" => query.OrderBy(b => b.Title).ThenBy(b => b.ID),

            "title_desc" => query.OrderByDescending(b => b.Title)
                .ThenBy(b => b.ID),

            "price" => query.OrderBy(b => b.Price).ThenBy(b => b.ID),

            "price_desc" => query.OrderByDescending(b => b.Price)
                .ThenBy(b => b.ID),

            "author" => query
                .OrderBy(b => b.Author == null
                    ? ""
                    : b.Author.FirstName + " " + b.Author.LastName)
                .ThenBy(b => b.ID),

            "author_desc" => query
                .OrderByDescending(b => b.Author == null
                    ? ""
                    : b.Author.FirstName + " " + b.Author.LastName)
                .ThenBy(b => b.ID),

            "year" => query.OrderBy(b => b.Year).ThenBy(b => b.ID),

            _ => query.OrderByDescending(b => b.Year)
                .ThenBy(b => b.ID)
        };

        var rows = query.Select(b => new BookListItem(
            b.ID,
            b.Title,
            b.Author == null
                ? ""
                : b.Author.FirstName + " " + b.Author.LastName,
            b.Genre == null ? "" : b.Genre.Name,
            b.Year,
            b.Price,
            b.Orders.Count));

        ViewBag.Search = search;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.Sort = sort;

        return View(await PaginatedList<BookListItem>
            .CreateAsync(rows, page, 8));
    }

    // GET: BOOKS/Details/5
    // GET: BOOKS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Include(b => b.Orders)
                .ThenInclude(o => o.Customer)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.ID == id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    // GET: BOOKS/Create
    // GET: Books/Create
    public IActionResult Create()
    {
        ViewData["AuthorID"] = new SelectList(
            _context.Author.OrderBy(a => a.LastName),
            "ID", "FullName");

        ViewData["GenreID"] = new SelectList(
            _context.Genre.OrderBy(g => g.Name),
            "ID", "Name");

        return View();
    }

    // POST: Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Year,Price,Description,AuthorID,GenreID")] Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Book.Add(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewData["AuthorID"] = new SelectList(
            _context.Author.OrderBy(a => a.LastName),
            "ID", "FullName", book.AuthorID);

        ViewData["GenreID"] = new SelectList(
            _context.Genre.OrderBy(g => g.Name),
            "ID", "Name", book.GenreID);

        return View(book);
    }

    // GET: BOOKS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book.FindAsync(id);

        if (book == null)
        {
            return NotFound();
        }

        var model = new BookEditViewModel
        {
            ID = book.ID,
            Title = book.Title,
            Price = book.Price,
            AuthorID = book.AuthorID,
            GenreID = book.GenreID
        };

        ViewData["AuthorID"] = new SelectList(
            await _context.Author.ToListAsync(),
            "ID", "FullName", model.AuthorID);

        ViewData["GenreID"] = new SelectList(
            await _context.Genre.ToListAsync(),
            "ID", "Name", model.GenreID);

        return View(model);
    }

    // POST: BOOKS/Edit/5
    // POST: BOOKS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("ID,Title,Price,AuthorID,GenreID")] Book book)
    {
        if (id != book.ID)
        {
            return NotFound();
        }

        _context.Update(book);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: BOOKS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book
            .FirstOrDefaultAsync(m => m.ID == id);
        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    // POST: BOOKS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var book = await _context.Book.FindAsync(id);
        if (book != null)
        {
            _context.Book.Remove(book);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookExists(int? id)
    {
        return _context.Book.Any(e => e.ID == id);
    }
    public record SuggestGenreRequest(string Description);

    [HttpPost]
    public IActionResult SuggestGenre(
        [FromBody] SuggestGenreRequest req,
        [FromServices] PredictionEnginePool<BookText, GenrePrediction> pool)
    {
        if (string.IsNullOrWhiteSpace(req.Description))
            return BadRequest("Descrierea este goală.");

        var p = pool.Predict("GenreClassifier",
            new BookText { Description = req.Description });

        return Json(new
        {
            genre = p.Genre,
            confidence = p.Score.Max()
        });
    }
}
