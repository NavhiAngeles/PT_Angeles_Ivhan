using Microsoft.AspNetCore.Mvc;

namespace PT_Angeles_Ivhan.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
