using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Models;
using Biblioteca.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        const int pageSize = 8;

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
            "year" => query.OrderBy(b => b.Year).ThenBy(b => b.ID),
            _ => query.OrderByDescending(b => b.Year)
                      .ThenBy(b => b.ID)
        };

        var total = await query.CountAsync();
        var totalPages = Math.Max(1,
            (int)Math.Ceiling(total / (double)pageSize));

        page = Math.Clamp(page, 1, totalPages);

        var books = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookListItem(
                b.ID,
                b.Title,
                b.Author == null
                    ? ""
                    : b.Author.FirstName + " " + b.Author.LastName,
                b.Genre == null ? "" : b.Genre.Name,
                b.Year,
                b.Price,
                b.Orders.Count))
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.Sort = sort;
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;

        return View(books);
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
    public IActionResult Create()
    {
        return View();
    }

    // POST: BOOKS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,Title,Year,Price,Description,AuthorID,Author,GenreID,Genre,Orders,Publishers")] Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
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
}
