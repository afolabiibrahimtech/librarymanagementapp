using librarymanagementapp.Data;
using librarymanagementapp.Models;
using librarymanagementapp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace librarymanagementapp.Controllers
{
    [Authorize]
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

        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Create()
        {
            BorrowCreateViewModel model = new BorrowCreateViewModel();
            model.BorrowDate = DateTime.Today;
            model.Students = _context.Students.ToList();
            model.Books = _context.Books.ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Create(BorrowCreateViewModel model)
        {
            foreach (var b in _context.Borrows.ToList())
            {
                if (b.BookId == model.BookId && b.ReturnDate == null)
                {
                    ModelState.AddModelError("BookId", "This book is already borrowed and has not been returned.");
                }
            }

            if (model.BorrowDate > DateTime.Today)
            {
                ModelState.AddModelError("BorrowDate", "Borrow date cannot be in the future.");
            }

            if (ModelState.IsValid)
            {
                BorrowModel borrow = new BorrowModel();
                borrow.StudentId = model.StudentId;
                borrow.BookId = model.BookId;
                borrow.BorrowDate = model.BorrowDate;

                _context.Borrows.Add(borrow);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            model.Students = _context.Students.ToList();
            model.Books = _context.Books.ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Staff")]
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