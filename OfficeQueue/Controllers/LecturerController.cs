using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OfficeQueue.Controllers;

[Authorize(Roles = "Lecturer")]
public class LecturerController : Controller
{
    public IActionResult Index() => View();
}