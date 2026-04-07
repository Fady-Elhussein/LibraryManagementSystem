using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.ViewModel
{
    public class BorrowVM
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }

        public DateTime ExpectedReturnDate { get; set; }

        public List<Book> Books { get; set; }
        public List<Member> Members { get; set; }
    }
}
