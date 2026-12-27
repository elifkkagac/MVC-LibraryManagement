using Microsoft.AspNetCore.Authorization;
using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly IService<CategoryRequest, CategoryResponse> _service;
        public CategoriesController(IService<CategoryRequest, CategoryResponse> service)
        {
            _service = service;
        }

        private void SetViewData() { }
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
        public IActionResult Create(CategoryRequest item)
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
            SetViewData();
            return View(item);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var item = _service.Edit(id);
            if (item is null) return NotFound();
            SetViewData();
            return View(item);
        }
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(CategoryRequest item)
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
            SetViewData();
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
    }
}
