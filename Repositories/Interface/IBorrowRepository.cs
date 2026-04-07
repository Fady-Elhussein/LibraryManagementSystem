using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories.Interface
{
    public interface IBorrowRepository
    {
        List<Borrow> GetAll(string status = null);
        void BorrowBook(int bookId, int memberId, DateTime expectedReturnDate);
        void ReturnBook(int borrowId);
        void Delete(int id);
        void UpdateReturnDate(int borrowId, DateTime newDate);
    }
}
