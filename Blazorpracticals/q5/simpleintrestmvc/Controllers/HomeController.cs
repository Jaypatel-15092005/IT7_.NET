using Microsoft.AspNetCore.Mvc;
using Simpleintrestmvc.Models;

namespace Simpleintrestmvc.Controllers
{
    public class HomeController : Controller
    {
        // Display input page
        public IActionResult Index()
        {
            return View();
        }

        // Receive values from form
        [HttpPost]
        public IActionResult Calculate(SimpleInterest model)
        {
            return View("Result", model);
        }
    }
}