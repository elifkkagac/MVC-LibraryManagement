using Microsoft.AspNetCore.Mvc;
namespace MVC.Controllers
{
    public class AccessController : Controller
    {
        [Route("/Home/AccessDenied")]
        public IActionResult Denied() => Content("Access denied. Admin role is required for this operation.");
    }
}
