using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberRepository _repo;

        public MemberController(IMemberRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index() => View(_repo.GetAll());

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Member m)
        {
            _repo.Add(m);
            return RedirectToAction("Index");
        }
   
        public IActionResult Edit(int id)
        {

            var member = _repo.GetById(id);
            
            return View(member);
        }

        [HttpPost]
        public IActionResult Edit(Member m)
        {
            _repo.Update(m);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}