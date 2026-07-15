using System.Net.Http.Json;
using Alarme.Domain.Common;
using Alarme.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace Alarme.Infrastructure.Http;

public sealed class EvolutionApiClient(HttpClient httpClient, IOptions<EvolutionApiOptions> options)
    : IEvolutionApiClient
{
    private readonly string _instance = options.Value.Instance;

    public async Task<Result> SendTextMessageAsync(string phoneNumber, string message, CancellationToken ct = default)
    {
        var body = new { number = phoneNumber, text = message };

        try
        {
            var response = await httpClient.PostAsJsonAsync($"/message/sendText/{_instance}", body, ct);

            return response.IsSuccessStatusCode
                ? Result.Ok()
                : Result.Fail($"Evolution API retornou {(int)response.StatusCode} ao enviar mensagem.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Fail($"Falha ao chamar Evolution API: {ex.Message}");
        }
    }
}
