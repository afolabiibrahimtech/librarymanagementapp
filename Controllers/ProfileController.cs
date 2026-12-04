using librarymanagementapp.Models;
using librarymanagementapp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace librarymanagementapp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ApplicationUser? user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            ProfileViewModel model = new ProfileViewModel();
            model.Email = user.Email;
            model.FullName = user.FullName;
            model.PhoneNumber = user.PhoneNumber;
            model.Role = await GetRole(user);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            ApplicationUser? user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                user.FullName = model.FullName;
                user.PhoneNumber = model.PhoneNumber;
                await _userManager.UpdateAsync(user);

                TempData["Message"] = "Your profile was updated.";
                return RedirectToAction("Index");
            }

            model.Email = user.Email;
            model.Role = await GetRole(user);
            return View(model);
        }

        private async Task<string> GetRole(ApplicationUser user)
        {
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return "Admin";
            }
            if (await _userManager.IsInRoleAsync(user, "Staff"))
            {
                return "Staff";
            }
            return "None";
        }
    }
}