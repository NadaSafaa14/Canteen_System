using Microsoft.AspNetCore.Mvc;

namespace Canteen_System.Controllers
{
    public class FoodItemController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
