using Microsoft.AspNetCore.Identity;
using OfficeQueue.DTOs;
using OfficeQueue.Models;

namespace OfficeQueue.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : IAuthService
{
    public async Task<LoginResult> LoginAsync(LoginDto dto)
    {
        var user = await userManager.FindByNameAsync(dto.UserName.Trim());

        if (user is not { IsActive: true }) return LoginResult.InvalidCredentials;

        var result = await signInManager.PasswordSignInAsync(
            user, dto.Password, isPersistent: false, lockoutOnFailure: true);

        if (result.Succeeded) return LoginResult.Success;
        if (result.IsLockedOut) return LoginResult.LockedOut;
        return LoginResult.InvalidCredentials;
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();
}