using Canteen_System.Models;
using Canteen_System.Repo.Interfaces;
using Canteen_System.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_System.Controllers
{
    public class StaffController : Controller
    {
        protected readonly IStaffRepo staffRepo;
        public StaffController(IStaffRepo staffRepo)
        {
            this.staffRepo = staffRepo;
        }
        public IActionResult Index()
        {
            var s = staffRepo.GetAll();
            return View(s);
        }
        public IActionResult Add()
        {
            var vm = new StaffVM
            {
                Users = staffRepo.GetAllAdmins()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Add(StaffVM vm)
        {
            var staff = new Staff
            {
                StaffName = vm.StaffName,
                JobTitle = vm.JobTitle,
                Phone = vm.Phone,
                Status = vm.Status,
                UserId = vm.UserId
            };
            staffRepo.Add(staff);
            staffRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var s = staffRepo.GetById(id);
            var vm = new StaffVM
            {
                Users = staffRepo.GetAllAdmins(),
                JobTitle = s.JobTitle,
                Phone = s.Phone,
                Status = s.Status,
                UserId = s.UserId,
                StaffName= s.StaffName,
                StaffID = s.StaffId
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Update(StaffVM staffVM)
        {
            var staff = new Staff
            {
                StaffName = staffVM.StaffName,
                JobTitle = staffVM.JobTitle,
                Phone = staffVM.Phone,
                Status = staffVM.Status,
                UserId = staffVM.UserId,
                StaffId = staffVM.StaffID
            };
            staffRepo.Update(staff);
            staffRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            staffRepo.Delete(id);
            staffRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
