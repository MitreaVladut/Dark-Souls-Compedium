using Dark_Souls_1_Wiki.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Dark_Souls_1_Wiki.Services
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterViewModel model);
        Task<SignInResult> LoginUserAsync(LoginViewModel model);
        Task LogoutUserAsync();
        Task SeedRolesAndAdminAsync(); // Metodă pentru a crea rolurile la pornire
    }
}