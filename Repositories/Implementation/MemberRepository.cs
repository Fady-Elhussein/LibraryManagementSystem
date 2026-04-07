using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interface;

namespace LibraryManagementSystem.Repositories.Implementation
{
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryDbContext _context;

        public MemberRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public List<Member> GetAll() => _context.Members.ToList();

        public Member GetById(int id) => _context.Members.Find(id);

        public void Add(Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
        }

        public void Update(Member member)
        {

            _context.Members.Update(member);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var m = GetById(id);
            _context.Members.Remove(m);
            _context.SaveChanges();
        }
    }
}
