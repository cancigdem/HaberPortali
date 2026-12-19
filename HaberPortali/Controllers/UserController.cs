using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using HaberPortali.Models;
using HaberPortali.Services;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Controllers
{
    [Authorize(Roles = IdentitySeed.AdminRole)]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly DashboardNotifier _dashboard;
        private readonly SignInManager<AppUser> _signInManager;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager,
            IMapper mapper, INotyfService notyf, DashboardNotifier dashboard, SignInManager<AppUser> signInManager)
        {
            _signInManager = signInManager;
            _dashboard = dashboard;
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.UserName).ToListAsync();
            var models = new List<UserModel>();
            foreach (var user in users)
            {
                var model = _mapper.Map<UserModel>(user);
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                models.Add(model);
            }
            return View(models);
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(_mapper.Map<UserModel>(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            var userName = model.UserName?.Trim() ?? string.Empty;
            var email = model.Email?.Trim() ?? string.Empty;
            if (ModelState.IsValid)
            {
                foreach (var error in await _userManager.CheckUserNameAndEmailAsync(user, userName, email))
                {
                    ModelState.AddModelError("", error);
                }
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var reset = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                if (!reset.Succeeded)
                {
                    foreach (var error in reset.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
            }

            user.UserName = userName;
            user.FullName = model.FullName.Trim();
            user.Email = email;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            if (user.Id == _userManager.GetUserId(User))
            {
                await _signInManager.RefreshSignInAsync(user);
            }
            _notyf.Success(string.IsNullOrEmpty(model.NewPassword) ? "Kullanıcı Güncellendi" : "Kullanıcı ve Parolası Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            var model = _mapper.Map<UserModel>(user);
            model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (await IsLastAdminAsync(user))
            {
                _notyf.Error("Son yönetici hesabı silinemez!");
                return RedirectToAction("Index");
            }

            if (user.Id == _userManager.GetUserId(User))
            {
                _notyf.Error("Kendi hesabınızı silemezsiniz!");
                return RedirectToAction("Index");
            }

            if (await _userManager.IsInRoleAsync(user, IdentitySeed.AdminRole))
            {
                _notyf.Error("Yönetici Üye Silinemez! Önce Admin yetkisini kaldırınız.");
                return RedirectToAction("Index");
            }

            await _userManager.DeleteAsync(user);
            await _dashboard.NotifyAsync($"Kullanıcı silindi: {user.UserName}");
            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UserRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var models = new List<UserRoleModel>();
            foreach (var role in await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync())
            {
                models.Add(new UserRoleModel
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                    RoleName = role.Name ?? string.Empty,
                    IsInRole = await _userManager.IsInRoleAsync(user, role.Name!)
                });
            }

            ViewData["UserName"] = user.UserName;
            ViewData["FullName"] = user.FullName;
            return View(models);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserRoleAdd(string userId, string roleId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var role = await _roleManager.FindByIdAsync(roleId);
            if (user == null || role == null)
            {
                return NotFound();
            }

            var result = await _userManager.AddToRoleAsync(user, role.Name!);
            if (result.Succeeded)
            {
                _notyf.Success($"{user.UserName} kullanıcısına {role.Name} yetkisi verildi");
                await _dashboard.NotifyAsync($"{user.UserName} kullanıcısına {role.Name} yetkisi verildi");
            }
            else
            {
                _notyf.Error(result.Errors.First().Description);
            }
            return RedirectToAction("UserRole", new { id = userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserRoleDelete(string userId, string roleId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var role = await _roleManager.FindByIdAsync(roleId);
            if (user == null || role == null)
            {
                return NotFound();
            }

            if (role.Name == IdentitySeed.AdminRole && await IsLastAdminAsync(user))
            {
                _notyf.Error("Son yönetici hesabının Admin yetkisi kaldırılamaz!");
                return RedirectToAction("UserRole", new { id = userId });
            }

            if (user.Id == _userManager.GetUserId(User) && role.Name == IdentitySeed.AdminRole)
            {
                _notyf.Error("Kendi Admin yetkinizi kaldıramazsınız!");
                return RedirectToAction("UserRole", new { id = userId });
            }

            var result = await _userManager.RemoveFromRoleAsync(user, role.Name!);
            if (result.Succeeded)
            {
                _notyf.Success($"{user.UserName} kullanıcısının {role.Name} yetkisi kaldırıldı");
                await _dashboard.NotifyAsync($"{user.UserName} kullanıcısının {role.Name} yetkisi kaldırıldı");
            }
            else
            {
                _notyf.Error(result.Errors.First().Description);
            }
            return RedirectToAction("UserRole", new { id = userId });
        }

        private async Task<bool> IsLastAdminAsync(AppUser user)
        {
            var admins = await _userManager.GetUsersInRoleAsync(IdentitySeed.AdminRole);
            return admins.Count <= 1 && admins.Any(a => a.Id == user.Id);
        }
    }
}
