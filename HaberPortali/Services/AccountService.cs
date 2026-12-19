using HaberPortali.Models;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace HaberPortali.Services
{
    public class AccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<ProfileModel> GetProfileAsync(AppUser user, ProfileModel? posted = null)
        {
            return new ProfileModel
            {
                UserName = posted?.UserName ?? user.UserName ?? string.Empty,
                FullName = posted?.FullName ?? user.FullName,
                Email = posted?.Email ?? user.Email ?? string.Empty,
                Roles = (await _userManager.GetRolesAsync(user)).ToList()
            };
        }

        public async Task<List<string>> UpdateProfileAsync(AppUser user, ProfileModel model)
        {
            var userName = model.UserName?.Trim() ?? string.Empty;
            var email = model.Email?.Trim() ?? string.Empty;
            var changePassword = !string.IsNullOrEmpty(model.NewPassword);

            var errors = await _userManager.CheckUserNameAndEmailAsync(user, userName, email);
            if (changePassword && string.IsNullOrEmpty(model.CurrentPassword))
            {
                errors.Add("Parolayı değiştirmek için mevcut parolanızı giriniz!");
            }
            if (errors.Count > 0)
            {
                return errors;
            }

            if (changePassword)
            {
                var passwordResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword!, model.NewPassword!);
                if (!passwordResult.Succeeded)
                {
                    return passwordResult.Errors.Select(e => e.Description).ToList();
                }
            }

            user.UserName = userName;
            user.FullName = model.FullName.Trim();
            user.Email = email;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return result.Errors.Select(e => e.Description).ToList();
            }

            await _signInManager.RefreshSignInAsync(user);
            return errors;
        }
    }
}
