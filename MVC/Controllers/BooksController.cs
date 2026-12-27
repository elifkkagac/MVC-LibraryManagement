using Microsoft.AspNetCore.Authorization;
using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly IService<BookRequest, BookResponse> _service;
        private readonly IService<CategoryRequest, CategoryResponse> _categoryService;
        private readonly IService<AuthorRequest, AuthorResponse> _authorService;
        public BooksController(IService<BookRequest, BookResponse> service
            , IService<CategoryRequest, CategoryResponse> categoryService
            , IService<AuthorRequest, AuthorResponse> authorService)
        {
            _service = service;
            _categoryService = categoryService;
            _authorService = authorService;
        }

        private void SetViewData(int categoryId = 0, List<int>? authorIds = null)
        {
            ViewBag.CategoryId = new SelectList(_categoryService.List(), "Id", "Name", categoryId);
            ViewBag.AuthorIds = new MultiSelectList(_authorService.List(), "Id", "Name", authorIds);
        }
        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }
        [AllowAnonymous]
        public IActionResult Index()
        {
            var list = _service.List();
            return View(list);
        }
        [Authorize]
        public IActionResult Details(int id)
        {
            var item = _service.Single(id);
            if (item is null) return NotFound();
            return View(item);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            SetViewData();
            return View();
        }
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(BookRequest item)
        {
            if (ModelState.IsValid)
            {
                var response = _service.Add(item);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);
                    return RedirectToAction(nameof(Details), new { id = response.Id });
                }
                ModelState.AddModelError("", response.Message);
            }
            SetViewData(item.CategoryId, item.AuthorIds);
            return View(item);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var item = _service.Edit(id);
            if (item is null) return NotFound();
            SetViewData(item?.CategoryId ?? 0, item?.AuthorIds);
            return View(item);
        }
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(BookRequest item)
        {
            if (ModelState.IsValid)
            {
                var response = _service.Update(item);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message);
                    return RedirectToAction(nameof(Details), new { id = response.Id });
                }
                ModelState.AddModelError("", response.Message);
            }
            SetViewData(item.CategoryId, item.AuthorIds);
            return View(item);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var item = _service.Single(id);
            if (item is null) return NotFound();
            return View(item);
        }
        [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = _service.Remove(id);
            SetTempData(response.Message, response.IsSuccessful ? "Message" : "Error");
            return RedirectToAction(nameof(Index));
        }
        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public IActionResult AddToSession(int bookId, [FromServices] APP.Services.BookSessionService session)
        {
            session.Add(bookId);
            return RedirectToAction("Index", "BookSession");
        }

    }
}
