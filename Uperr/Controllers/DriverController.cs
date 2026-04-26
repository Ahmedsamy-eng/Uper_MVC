using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;
using Web_Ahmed_Atef_524072_W2.View_Models;

namespace Web_Ahmed_Atef_524072_W2.Controllers
{
    public class DriverController : Controller
    {
        private IDriverRepo repo;
        private IUserRepo userrepo;
        public DriverController(IDriverRepo repo, IUserRepo userrepo)
        {
            this.repo = repo;
            this.userrepo = userrepo;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var vm = repo.GetAll().Select(o => new DriverVM
            {
                DriverId = o.DriverId,
                Name = o.Name,
                LicenceNumber = o.LicenceNumber,
                Phone = o.Phone,
                Status = o.Status,
                UserName = o.user.Name,
            }).ToList();
            return View(vm);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            var vm = new DriverVM
            {
                userss = userrepo.GetAll().Where(o => o.Role == "Admin")
                .Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList()
            };
            return View(vm);
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DriverVM vm)
        {
            repo.Add(new Driver
            {
                Name = vm.Name,
                LicenceNumber =vm.LicenceNumber,
                Status = "Available",
                Phone = vm.Phone,
                UserId = vm.UserId,
                
            });
            return RedirectToAction("Index");
        }
        
    }
}
