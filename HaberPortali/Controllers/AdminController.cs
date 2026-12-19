using AspNetCoreHero.ToastNotification.Abstractions;
using HaberPortali.Models;
using HaberPortali.Services;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HaberPortali.Controllers
{
    [Authorize(Roles = IdentitySeed.AdminRole)]
    public class AdminController : Controller
    {
        private readonly DashboardNotifier _dashboard;
        private readonly AccountService _accountService;
        private readonly UserManager<AppUser> _userManager;
        private readonly INotyfService _notyf;

        public AdminController(DashboardNotifier dashboard, AccountService accountService,
            UserManager<AppUser> userManager, INotyfService notyf)
        {
            _dashboard = dashboard;
            _accountService = accountService;
            _userManager = userManager;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _dashboard.GetDashboardAsync());
        }

        public async Task<IActionResult> Account()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }
            return View(await _accountService.GetProfileAsync(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Account(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }
            if (!ModelState.IsValid)
            {
                return View(await _accountService.GetProfileAsync(user, model));
            }

            var errors = await _accountService.UpdateProfileAsync(user, model);
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    ModelState.AddModelError("", error);
                }
                return View(await _accountService.GetProfileAsync(user, model));
            }

            _notyf.Success(string.IsNullOrEmpty(model.NewPassword) ? "Hesap bilgileriniz güncellendi" : "Hesap bilgileriniz ve parolanız güncellendi");
            return RedirectToAction("Account");
        }
    }
}
