namespace Alarme.Web.Auth;

public sealed class AuthOptions
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
