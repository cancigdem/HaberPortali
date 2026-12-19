using Microsoft.AspNetCore.Identity;

namespace HaberPortali.Models
{
    public static class UserManagerExtensions
    {
        public static async Task<List<string>> CheckUserNameAndEmailAsync(this UserManager<AppUser> userManager,
            AppUser user, string userName, string email)
        {
            var errors = new List<string>();
            var allowed = userManager.Options.User.AllowedUserNameCharacters;
            if (userName.Any(c => !allowed.Contains(c)))
            {
                errors.Add(userManager.ErrorDescriber.InvalidUserName(userName).Description);
            }

            var sameName = await userManager.FindByNameAsync(userName);
            if (sameName != null && sameName.Id != user.Id)
            {
                errors.Add(userManager.ErrorDescriber.DuplicateUserName(userName).Description);
            }

            var sameEmail = await userManager.FindByEmailAsync(email);
            if (sameEmail != null && sameEmail.Id != user.Id)
            {
                errors.Add(userManager.ErrorDescriber.DuplicateEmail(email).Description);
            }
            return errors;
        }
    }
}
