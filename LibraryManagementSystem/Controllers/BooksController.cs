using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _context.Books
            .Include(b => b.Department)
            .Where(b => !b.IsDeleted)
            .OrderBy(b => b.Title)
            .ToListAsync();
        return View(books);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var book = await _context.Books
            .Include(b => b.Department)
            .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
        if (book == null) return NotFound();
        return View(book);
    }

    public IActionResult Create()
    {
        ViewData["DepartmentId"] = new SelectList(_context.Departments.Where(d => !d.IsDeleted).ToList(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (ModelState.IsValid)
        {
            book.CreatedDate = DateTime.Now;
            book.CreatedBy = User.Identity?.Name;
            book.IsActive = true;
            book.IsDeleted = false;
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["DepartmentId"] = new SelectList(_context.Departments.Where(d => !d.IsDeleted).ToList(), "Id", "Name");
        return View(book);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var book = await _context.Books.FindAsync(id);
        if (book == null || book.IsDeleted) return NotFound();
        ViewData["DepartmentId"] = new SelectList(_context.Departments.Where(d => !d.IsDeleted).ToList(), "Id", "Name", book.DepartmentId);
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                book.LastModifiedDate = DateTime.Now;
                book.LastModifiedBy = User.Identity?.Name;
                _context.Books.Update(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(book.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["DepartmentId"] = _context.Departments.Where(d => !d.IsDeleted).ToList();
        return View(book);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var book = await _context.Books.FindAsync(id);
        if (book == null || book.IsDeleted) return NotFound();
        book.IsDeleted = true;
        book.LastModifiedDate = DateTime.Now;
        book.LastModifiedBy = User.Identity?.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookExists(int id)
    {
        return _context.Books.Any(b => b.Id == id && !b.IsDeleted);
    }
}