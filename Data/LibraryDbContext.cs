using librarymanagementapp.Models;
using Microsoft.EntityFrameworkCore;

namespace librarymanagementapp.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        public DbSet<BookModel> Books { get; set; }
        public DbSet<StudentModel> Students { get; set; }
        public DbSet<BorrowModel> Borrows { get; set; }
    }
}