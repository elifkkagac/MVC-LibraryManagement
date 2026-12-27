using APP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace MVC.Controllers
{
    [Authorize]
    public class BookSessionController : Controller
    {
        private readonly BookSessionService _service;
        public BookSessionController(BookSessionService service) { _service = service; }
        public IActionResult Index() => View(_service.Get());
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Add(int bookId) { _service.Add(bookId); return RedirectToAction(nameof(Index)); }
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Remove(int bookId) { _service.Remove(bookId); return RedirectToAction(nameof(Index)); }
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Clear() { _service.Clear(); return RedirectToAction(nameof(Index)); }
    }
}
