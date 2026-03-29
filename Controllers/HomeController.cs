using Ch02Ex2FutureValue.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ch02Ex2FutureValue.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.FV = 0; return View();
        }
        [HttpPost]
        public IActionResult Index(FutureValueModel model)
        {

            if (ModelState.IsValid) {
                ViewBag.FV = model.CalculateFutureValue(); return View(model);
            }
            else
            {
                ViewBag.FV = 0;
            }
            return View(model);
            
        }

    }
}


