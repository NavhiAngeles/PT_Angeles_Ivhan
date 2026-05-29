using Microsoft.AspNetCore.Mvc;

namespace PT_Angeles_Ivhan.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
