
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Repositories.Implementation
{

    public class BorrowRepository : IBorrowRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Borrow> GetAll(string status = null)
        {
            var query = _context.Borrows
                .Include(b => b.Book)
                .Include(b => b.Member)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(b => b.Status == status);

            return query.ToList();
        }

        public void BorrowBook(int bookId, int memberId, DateTime expectedReturnDate)
        {
            var book = _context.Books.Find(bookId);

            if (book.AvailableCopies <= 0)
                throw new Exception("No copies available");

            book.AvailableCopies--;

            var borrow = new Borrow
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now,
                ReturnDate = expectedReturnDate,
                Status = "Borrowed"
            };

            _context.Borrows.Add(borrow);
            _context.SaveChanges();
        }

        public void ReturnBook(int borrowId)
        {
            var borrow = _context.Borrows.Find(borrowId);

            borrow.Status = "Returned";
            borrow.ReturnDate = DateTime.Now;

            var book = _context.Books.Find(borrow.BookId);
            book.AvailableCopies++;

            _context.SaveChanges();
        }

        public void UpdateReturnDate(int borrowId, DateTime newDate)
        {
            var borrow = _context.Borrows.Find(borrowId);
            borrow.ReturnDate = newDate;

            _context.SaveChanges();
        }
        public void Delete(int Id)
        {
            var borrow = _context.Borrows.Find(Id);
            _context.Remove(borrow);

            _context.SaveChanges();
        }
    }
}
