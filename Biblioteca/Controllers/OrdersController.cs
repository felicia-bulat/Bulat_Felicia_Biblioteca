using Biblioteca.Data;
using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class OrdersController : Controller
{
    private readonly LibraryContext _context;

    public OrdersController(LibraryContext context)
    {
        _context = context;
    }

    // GET: Orders
    public async Task<IActionResult> Index(int? customerId)
    {
        var orders = _context.Order
            .Include(o => o.Customer)
            .Include(o => o.Book)
            .AsNoTracking()
            .AsQueryable();

        if (customerId.HasValue)
        {
            orders = orders.Where(
                o => o.CustomerID == customerId.Value);
        }

        ViewData["CustomerID"] = new SelectList(
            await _context.Customer.OrderBy(c => c.Name).ToListAsync(),
            "CustomerID", "Name", customerId);

        return View(await orders
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderID)
            .ToListAsync());
    }

    // GET: Orders/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var order = await _context.Order
            .Include(o => o.Customer)
            .Include(o => o.Book)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderID == id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    // GET: Orders/Create
    public IActionResult Create()
    {
        PopulateDropdowns();

        return View(new Order
        {
            OrderDate = DateTime.Today
        });
    }

    // POST: Orders/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("CustomerID,BookID,OrderDate")] Order order)
    {
        ModelState.Remove(nameof(Order.Customer));
        ModelState.Remove(nameof(Order.Book));

        await ValidateReferences(order.CustomerID, order.BookID);

        if (ModelState.IsValid)
        {
            _context.Order.Add(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        PopulateDropdowns(order.CustomerID, order.BookID);
        return View(order);
    }

    // GET: Orders/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var order = await _context.Order.FindAsync(id);

        if (order == null)
            return NotFound();

        PopulateDropdowns(order.CustomerID, order.BookID);

        return View(order);
    }

    // POST: Orders/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("OrderID,CustomerID,BookID,OrderDate")] Order model)
    {
        if (id != model.OrderID)
            return NotFound();

        var order = await _context.Order.FindAsync(id);

        if (order == null)
            return NotFound();

        ModelState.Remove(nameof(Order.Customer));
        ModelState.Remove(nameof(Order.Book));

        await ValidateReferences(model.CustomerID, model.BookID);

        if (ModelState.IsValid)
        {
            // Actualizăm doar proprietățile permise.
            order.CustomerID = model.CustomerID;
            order.BookID = model.BookID;
            order.OrderDate = model.OrderDate;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Order
                    .AnyAsync(o => o.OrderID == id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        PopulateDropdowns(model.CustomerID, model.BookID);
        return View(model);
    }

    // GET: Orders/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var order = await _context.Order
            .Include(o => o.Customer)
            .Include(o => o.Book)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.OrderID == id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    // POST: Orders/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var order = await _context.Order.FindAsync(id);

        if (order != null)
        {
            _context.Order.Remove(order);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private void PopulateDropdowns(
        int? customerId = null, int? bookId = null)
    {
        ViewData["CustomerID"] = new SelectList(
            _context.Customer.AsNoTracking().OrderBy(c => c.Name),
            "CustomerID", "Name", customerId);

        ViewData["BookID"] = new SelectList(
            _context.Book.AsNoTracking().OrderBy(b => b.Title),
            "ID", "Title", bookId);
    }

    private async Task ValidateReferences(int customerId, int bookId)
    {
        if (!await _context.Customer
            .AnyAsync(c => c.CustomerID == customerId))
        {
            ModelState.AddModelError(
                "CustomerID", "Alege un cititor valid.");
        }

        if (!await _context.Book.AnyAsync(b => b.ID == bookId))
        {
            ModelState.AddModelError(
                "BookID", "Alege o carte validă.");
        }
    }
}