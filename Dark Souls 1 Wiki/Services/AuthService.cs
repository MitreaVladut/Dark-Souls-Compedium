using Dark_Souls_1_Wiki.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Dark_Souls_1_Wiki.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        public async Task<IdentityResult> RegisterUserAsync(RegisterViewModel model)
        {
            var user = new IdentityUser { UserName = model.UserName, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                await _signInManager.SignInAsync(user, isPersistent: false);
            }
            return result;
        }

        public async Task<SignInResult> LoginUserAsync(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                return await _signInManager.PasswordSignInAsync(user.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
            }

            return SignInResult.Failed;
        }

        public async Task LogoutUserAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task SeedRolesAndAdminAsync()
        {
            // Create roles if they don't exist
            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole("User"));

            // Seed Admin Account
            var adminEmail = "gwyn@lordran.com";
            if (await _userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser { UserName = "Gwyn Lord of Cinder", Email = adminEmail };
                var result = await _userManager.CreateAsync(admin, "admin123");
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // Seed Standard User 1
            var user1Email = "solaire@lordran.com";
            if (await _userManager.FindByEmailAsync(user1Email) == null)
            {
                var user1 = new IdentityUser { UserName = "Solaire of Astora", Email = user1Email };
                var result = await _userManager.CreateAsync(user1, "user123");
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user1, "User");
                }
            }

            // Seed Standard User 2
            var user2Email = "siegmeyer@lordran.com";
            if (await _userManager.FindByEmailAsync(user2Email) == null)
            {
                var user2 = new IdentityUser { UserName = "Siegmeyer of Catarina", Email = user2Email };
                var result = await _userManager.CreateAsync(user2, "user123");
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user2, "User");
                }
            }
        }
    }
}