using System.Security.Claims;
using Alarme.Web.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Alarme.Web.Pages;

[AllowAnonymous]
public class LoginModel(IOptions<AuthOptions> authOptions) : PageModel
{
    [BindProperty]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    public string? Erro { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var opts = authOptions.Value;
        var credenciaisValidas = Username == opts.Username
            && !string.IsNullOrEmpty(opts.PasswordHash)
            && PasswordHasher.Verify(Password, opts.PasswordHash);

        if (!credenciaisValidas)
        {
            Erro = "Usuário ou senha inválidos.";
            return Page();
        }

        var claims = new List<Claim> { new(ClaimTypes.Name, Username) };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToPage("/Lembretes/Index");
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Login");
    }
}
