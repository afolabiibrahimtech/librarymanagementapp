using librarymanagementapp.Data;
using librarymanagementapp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace librarymanagementapp.Controllers
{
    public class BorrowController : Controller
    {
        private readonly LibraryDbContext _context;

        public BorrowController(LibraryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<BorrowModel> borrows = _context.Borrows
                .Include(b => b.Student)
                .Include(b => b.Book)
                .ToList();

            return View(borrows);
        }

        public IActionResult Create()
        {
            ViewBag.Students = _context.Students.ToList();
            ViewBag.Books = _context.Books.ToList();

            BorrowModel borrow = new BorrowModel();
            borrow.BorrowDate = DateTime.Today;
            return View(borrow);
        }

        [HttpPost]
        public IActionResult Create(BorrowModel borrow)
        {
            foreach (var b in _context.Borrows.ToList())
            {
                if (b.BookId == borrow.BookId && b.ReturnDate == null)
                {
                    ModelState.AddModelError("BookId", "This book is already borrowed and has not been returned.");
                }
            }

            if (borrow.BorrowDate > DateTime.Today)
            {
                ModelState.AddModelError("BorrowDate", "Borrow date cannot be in the future.");
            }

            if (ModelState.IsValid)
            {
                _context.Borrows.Add(borrow);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Students = _context.Students.ToList();
            ViewBag.Books = _context.Books.ToList();
            return View(borrow);
        }

        [HttpPost]
        public IActionResult Return(int id)
        {
            BorrowModel? borrow = _context.Borrows.Find(id);

            if (borrow != null && borrow.ReturnDate == null)
            {
                borrow.ReturnDate = DateTime.Today;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}