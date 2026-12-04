using librarymanagementapp.Data;
using librarymanagementapp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace librarymanagementapp.Controllers
{
    [Authorize]
    public class BookController : Controller
    {
        private readonly LibraryDbContext _context;

        public BookController(LibraryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<BookModel> books = _context.Books.ToList();
            return View(books);
        }

        public IActionResult Details(int id)
        {
            BookModel? book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Create(BookModel book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Edit(int id)
        {
            BookModel? book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Edit(BookModel book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Update(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            BookModel? book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            BookModel? book = _context.Books.Find(id);
            if (book == null)
            {
                return RedirectToAction("Index");
            }

            bool hasBorrows = _context.Borrows.Any(b => b.BookId == id);
            if (hasBorrows)
            {
                TempData["Error"] = "\"" + book.Title + "\" cannot be deleted because it has borrowing records.";
                return RedirectToAction("Index");
            }

            _context.Books.Remove(book);
            _context.SaveChanges();
            TempData["Message"] = "\"" + book.Title + "\" was deleted.";
            return RedirectToAction("Index");
        }
    }
}