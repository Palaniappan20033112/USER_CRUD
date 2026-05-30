using Microsoft.AspNetCore.Mvc;
using User_CRUD.Models;

namespace User_CRUD.Controllers
{
    public class UserController : Controller
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Index(
            string sortOrder,
            int page = 1,
            int pageSize = 5,
            string searchQuery = "")
        {
            // Removed redundant ViewBag items. Using only Model properties now.
            var vm = _userService.GetUserTable(page, pageSize, searchQuery, sortOrder, false, 0);
            return View(vm);
        }

        [HttpGet]
        public IActionResult UserTableRow(
            int page = 1,
            int pageSize = 5,
            string searchQuery = "",
            string sortOrder = "",
            bool orderByDescending = false,
            int orderByAttributeIndex = 0)
        {
            var vm = _userService.GetUserTable(page, pageSize, searchQuery, sortOrder, orderByDescending, orderByAttributeIndex);
            return PartialView("_UserTable", vm);
        }

        [HttpGet] public IActionResult Details(int id) => _userService.GetById(id) is User u ? View(u) : NotFound();
        [HttpGet] public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid) return View(user);
            _userService.Create(user);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet] public IActionResult Edit(int id) => _userService.GetById(id) is User u ? View(u) : NotFound();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User user)
        {
            if (!ModelState.IsValid) return View(user);
            _userService.Update(user);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet] public IActionResult Delete(int id) => _userService.GetById(id) is User u ? View(u) : NotFound();

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _userService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}