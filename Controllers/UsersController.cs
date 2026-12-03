using librarymanagementapp.Models;
using librarymanagementapp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace librarymanagementapp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            List<UserRoleViewModel> model = new List<UserRoleViewModel>();

            foreach (var user in _userManager.Users.ToList())
            {
                UserRoleViewModel item = new UserRoleViewModel();
                item.Id = user.Id;
                item.Email = user.Email ?? "";
                item.FullName = user.FullName;

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    item.Role = "Admin";
                }
                else if (await _userManager.IsInRoleAsync(user, "Staff"))
                {
                    item.Role = "Staff";
                }
                else
                {
                    item.Role = "None";
                }

                model.Add(item);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakeStaff(string id)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(id);

            if (user != null && !await _userManager.IsInRoleAsync(user, "Staff"))
            {
                await _userManager.AddToRoleAsync(user, "Staff");
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveStaff(string id)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(id);

            if (user != null && await _userManager.IsInRoleAsync(user, "Staff"))
            {
                await _userManager.RemoveFromRoleAsync(user, "Staff");
            }

            return RedirectToAction("Index");
        }
    }
}