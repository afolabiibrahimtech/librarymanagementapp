using librarymanagementapp.Models;
using System.ComponentModel.DataAnnotations;

namespace librarymanagementapp.ViewModels
{
    public class BorrowCreateViewModel
    {
        [Display(Name = "Student")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a student.")]
        public int StudentId { get; set; }

        [Display(Name = "Book")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a book.")]
        public int BookId { get; set; }

        [Display(Name = "Borrow Date")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Please enter the borrow date.")]
        public DateTime BorrowDate { get; set; }

        public List<StudentModel> Students { get; set; } = new List<StudentModel>();

        public List<BookModel> Books { get; set; } = new List<BookModel>();
    }
}