using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;

namespace Web_Ahmed_Atef_524072_W2.Controllers
{
    public class UserController : Controller
    {
        private IUserRepo repo;
        public UserController(IUserRepo repo)
        {
            this.repo = repo;
        }
        // GET: UserController
        public ActionResult Index(string? search)
        {
            var u = repo.Search(search).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                u = u.Where(o => o.Name.Contains(search));
            }
            u.ToList();
            return View(u);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            repo.Add(user);
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(repo.GetById(id));
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, User user)
        {
            repo.Update(user);
            return RedirectToAction("Index");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(repo.GetById(id));
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, User user)
        {
            repo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
