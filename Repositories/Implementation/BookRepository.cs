using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interface;

namespace LibraryManagementSystem.Repositories.Implementation
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Book> GetAll() => _context.Books.ToList();

        public Book GetById(int id) => _context.Books.Find(id);

        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var b = _context.Books.Find(id);
            _context.Books.Remove(b);
            _context.SaveChanges();
        }
    }
}
