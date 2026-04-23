using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.Entities;

namespace LibraryManagementSystem.Controllers;

[Authorize]
public class BookSubscriptionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BookSubscriptionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var bookSubscriptions = await _context.BookSubscriptions
            .Include(bs => bs.Book)
            .Include(bs => bs.User)
            .Where(bs => !bs.IsDeleted)
            .ToListAsync();
        return View(bookSubscriptions);
    }

    public IActionResult Create(int? bookId)
    {
        ViewData["BookId"] = _context.Books.Where(b => !b.IsDeleted).ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookSubscription bookSubscription)
    {
        if (ModelState.IsValid)
        {
            bookSubscription.UserId = int.Parse(_userManager.GetUserId(User)!);
            bookSubscription.CreatedDate = DateTime.Now;
            bookSubscription.CreatedBy = User.Identity?.Name;
            bookSubscription.IsActive = true;
            bookSubscription.IsDeleted = false;
            _context.BookSubscriptions.Add(bookSubscription);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["BookId"] = _context.Books.Where(b => !b.IsDeleted).ToList();
        return View(bookSubscription);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var bookSubscription = await _context.BookSubscriptions.FindAsync(id);
        if (bookSubscription == null || bookSubscription.IsDeleted) return NotFound();
        bookSubscription.IsDeleted = true;
        bookSubscription.LastModifiedDate = DateTime.Now;
        bookSubscription.LastModifiedBy = User.Identity?.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}