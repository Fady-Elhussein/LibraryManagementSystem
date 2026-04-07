using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interface;
using LibraryManagementSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IBorrowRepository _borrowRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IMemberRepository _memberRepo;

        public BorrowController(
            IBorrowRepository borrowRepo,
            IBookRepository bookRepo,
            IMemberRepository memberRepo)
        {
            _borrowRepo = borrowRepo;
            _bookRepo = bookRepo;
            _memberRepo = memberRepo;
        }

        // 🔹 View + Filter
        public IActionResult Index(string status)
        {
            var data = _borrowRepo.GetAll(status);
            return View(data);
        }

        // 🔹 Borrow
        public IActionResult Create()
        {
            var vm = new BorrowVM
            {
                Books = _bookRepo.GetAll(),
                Members = _memberRepo.GetAll()
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(BorrowVM vm)
        {
            try
            {
                _borrowRepo.BorrowBook(vm.BookId, vm.MemberId, vm.ExpectedReturnDate);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                vm.Books = _bookRepo.GetAll();
                vm.Members = _memberRepo.GetAll();
                return View(vm);
            }

            return RedirectToAction("Index");
        }

        // 🔹 Return Book
        public IActionResult Return(int id)
        {
            _borrowRepo.ReturnBook(id);
            return RedirectToAction("Index");
        }

        // 🔹 Update Return Date
        public IActionResult Edit(int id)
        {
            var borrow = _borrowRepo.GetAll().FirstOrDefault(b => b.BorrowId == id);
            return View(borrow);
        }

        [HttpPost]
        public IActionResult Edit(Borrow model)
        {
            _borrowRepo.UpdateReturnDate(model.BorrowId, (DateTime)model.ReturnDate);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _borrowRepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
