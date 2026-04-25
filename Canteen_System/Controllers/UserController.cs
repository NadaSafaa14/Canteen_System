using Azure.Messaging;
using Canteen_System.Models;
using Canteen_System.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_System.Controllers
{
    public class UserController : Controller
    {
        protected readonly IUserRepo userRepo;
        public UserController(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }
        public IActionResult Index()
        {
            var users = userRepo.GetAll();
            return View(users);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(User user)
        {
            //if(user.Password.Length < 8)
            //{
            //    return Content("Must Be Greater Than 8");
            //}
            //else if(user.Phone.Length > 11 || user.Phone.Length < 11)
            //{
            //    return Content("Must be 11 numbers");
            //}

            if(ModelState.IsValid)
            {
                userRepo.Add(user);
                userRepo.Save();
                return RedirectToAction("Index");
            }
            return View(user);
        }
        public IActionResult Update(int id)
        {
            var user = userRepo.GetById(id);
            return View(user);
        }
        [HttpPost]
        public IActionResult Update(User user)
        {
            //if (user.Password.Length < 8)
            //{
            //    return Content("Must Be Greater Than 8");
            //}
            //else if (user.Phone.Length > 11 || user.Phone.Length < 11)
            //{
            //    return Content("Must be 11 numbers");
            //}

            userRepo.Update(user);
            userRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            userRepo.Delete(id);
            userRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
