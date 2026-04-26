using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;
using Web_Ahmed_Atef_524072_W2.View_Models;

namespace Web_Ahmed_Atef_524072_W2.Controllers
{
    public class RideController : Controller
    {
        private IRideRepo repo;
        private IVehicleTypeRepo vrepo;
        private IUserRepo userrepo;
        private IDriverRepo drepo;
        public RideController(IRideRepo repo, IVehicleTypeRepo vrepo, IUserRepo userrepo, IDriverRepo drepo)
        {
            this.repo = repo;
            this.userrepo = userrepo;
            this.drepo = drepo;
            this.vrepo = vrepo;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var vm = repo.GetAll().Select(o => new RideVM
            {
                RideId = o.RideId,
                PickupLocation = o.PickupLocation,
                DropoffLocation = o.DropoffLocation,
                RideDateTime = o.RideDateTime,
                Fare = o.Fare,
                Status = o.Status,
                DriverId = o.DriverId,
                VehicleTypeId = o.VehicleTypeId,
                UserId = o.UserId,
                UserName = o.user.Name,
                DriverName = o.driver.Name,
                VehicleTypeIdName = o.vehicleType.Name
                
            }).ToList();
            return View(vm);
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            var vm = new RideVM
            {
                users = userrepo.GetAll().Where(o => o.Role == "Admin")
                .Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList(),
                drivers = drepo.GetAll().Where(o => o.Status == "Available")
                .Select(o => new SelectListItem
                {
                    Value = o.DriverId.ToString(),
                    Text = o.Name,
                }).ToList(),
                vehicels = vrepo.GetAll()
                .Select(o => new SelectListItem
                {
                    Value = o.VehicleTypeId.ToString(),
                    Text = o.Name,
                }).ToList(),
            };
            return View(vm);
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Ride vm)
        {
            repo.Add(new Ride
            {
                PickupLocation = vm.PickupLocation,
                DropoffLocation = vm.DropoffLocation,
                RideDateTime = DateTime.Now,
                Fare = vm.Fare,
                Status = "Requested",
                DriverId = vm.DriverId,
                UserId = vm.UserId,
                VehicleTypeId = vm.VehicleTypeId,
                
            });
            var d = drepo.GetById(vm.DriverId);
            if (d != null)
            {
                d.Status = "Busy";
            }
            drepo.Update(d);

            return RedirectToAction("Index");
        }
        public ActionResult com(int id)
        {
            var r = repo.GetById(id);
            if(r != null)
            {
                r.Status = "Completed";

            }
            repo.Update(r);
            

            var d = drepo.GetById(r.DriverId);
            if(d != null)
            {
                d.Status = "Available";
            }
            drepo.Update(d);

            return RedirectToAction("Index");
        }
    }
}
