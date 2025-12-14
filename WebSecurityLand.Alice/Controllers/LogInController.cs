using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebSecurityLand.Alice.Services;

namespace WebSecurityLand.Alice.Controllers;

public class LogInController(IUserService userService) : Controller
{
    [HttpGet("/login")]
    public IActionResult Login() => View();

    [HttpPost("/login")]
    public async Task<IActionResult> PostLoginAsync(string inputName, string inputPassword)
    {
        if (!IsValidatedInputName(inputName)|| !IsValidatedInputPassword(inputPassword))
            return new UnauthorizedResult();

        var user = await userService.GetUserAsync(inputName, inputPassword);

        if (user is null)
            return new UnauthorizedResult();

        var claims = new Claim[]
        {
            new (ClaimTypes.NameIdentifier, user.Id.ToString("N")),
            new (ClaimTypes.Name, user.Name),
            new (ClaimTypes.Email, user.EMailAddress)
        };

        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

        return LocalRedirect("/");
    }

    [HttpGet("/logout")]
    public async Task<IActionResult> LogoutAsync(string inputName, string inputPassword)
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return LocalRedirect("/");
    }

    private static bool IsValidatedInputName(string inputName)
    {
        return !string.IsNullOrWhiteSpace(inputName);
    }

    private static bool IsValidatedInputPassword(string inputPassword)
    {
        return !string.IsNullOrWhiteSpace(inputPassword) && inputPassword.Length >= 8;
    }
}