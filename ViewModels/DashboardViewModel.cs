using librarymanagementapp.Models;

namespace librarymanagementapp.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }
        public int TotalStudents { get; set; }
        public List<BorrowModel> RecentBorrows { get; set; } = new List<BorrowModel>();
    }
}