namespace Alarme.Infrastructure.Http;

public sealed class EvolutionApiOptions
{
    public string BaseUrl { get; set; } = string.Empty;
    public string Instance { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
