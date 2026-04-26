using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;
using Web_Ahmed_Atef_524072_W2.View_Models;

namespace Web_Ahmed_Atef_524072_W2.Controllers
{
    public class VehicleTypeController : Controller
    {
        private IVehicleTypeRepo repo;
        private IUserRepo userrepo;
        public VehicleTypeController(IVehicleTypeRepo repo, IUserRepo userrepo)
        {
            this.repo = repo;
            this.userrepo = userrepo;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var vm = repo.GetAll().Select(o => new VehicelTypeVM
            {
                VehicleTypeId = o.VehicleTypeId,
                Name = o.Name,
                BaseFare = o.BaseFare,
                UserName = o.user.Name,
                UserId = o.UserId
            }).ToList();
            return View(vm);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            var vm = new VehicelTypeVM
            {
                userss = userrepo.GetAll().Where(o => o.Role == "Admin")
                .Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList(),
            };
            return View(vm);
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(VehicelTypeVM vm)
        {
            repo.Add(new VehicleType
            {
                VehicleTypeId = vm.VehicleTypeId,
                Name = vm.Name,
                BaseFare = vm.BaseFare,
                UserId = vm.UserId
            });
            
            return RedirectToAction("Index");
        }
        
    }
}
