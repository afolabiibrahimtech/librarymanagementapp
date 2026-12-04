using System.Diagnostics;
using librarymanagementapp.Data;
using librarymanagementapp.Models;
using librarymanagementapp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace librarymanagementapp.Controllers
{
    public class HomeController : Controller
    {
        private readonly LibraryDbContext _context;

        public HomeController(LibraryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardViewModel model = new DashboardViewModel();

            model.TotalBooks = _context.Books.Count();
            model.BorrowedBooks = _context.Borrows.Count(b => b.ReturnDate == null);
            model.AvailableBooks = model.TotalBooks - model.BorrowedBooks;
            model.TotalStudents = _context.Students.Count();

            model.RecentBorrows = _context.Borrows
                .Include(b => b.Student)
                .Include(b => b.Book)
                .OrderByDescending(b => b.BorrowDate)
                .Take(5)
                .ToList();

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}