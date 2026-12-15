using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace OfficeQueue.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult index() => View();

    }
}
