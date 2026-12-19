using Microsoft.AspNetCore.Identity;

namespace HaberPortali.Models
{
    public static class IdentitySeed
    {
        public const string AdminRole = "Admin";
        public const string MemberRole = "Uye";

        public static async Task EnsureRoleAsync(RoleManager<AppRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new AppRole { Name = roleName });
            }
        }

        public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
        {
            var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
            await EnsureRoleAsync(roleManager, AdminRole);
            await EnsureRoleAsync(roleManager, MemberRole);

            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            if ((await userManager.GetUsersInRoleAsync(AdminRole)).Count > 0)
            {
                return;
            }

            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeed));
            var userName = config["DemoAdmin:UserName"];
            var email = config["DemoAdmin:Email"];
            var password = config["DemoAdmin:Password"];
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Demo yönetici oluşturulmadı. appsettings.Development.json dosyasındaki DemoAdmin bilgilerini kontrol ediniz.");
                return;
            }

            if (await userManager.FindByNameAsync(userName) != null ||
                (!string.IsNullOrWhiteSpace(email) && await userManager.FindByEmailAsync(email) != null))
            {
                logger.LogWarning("Demo yönetici oluşturulmadı: {UserName} kullanıcı adı veya {Email} e-postası başka bir hesapta kayıtlı.", userName, email);
                return;
            }

            var user = new AppUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true,
                FullName = config["DemoAdmin:FullName"] ?? "Site Yöneticisi"
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                logger.LogWarning("Demo yönetici oluşturulamadı: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }
            await userManager.AddToRoleAsync(user, AdminRole);
        }
    }
}
