using Alarme.Domain.Common;

namespace Alarme.Domain.Interfaces;

public interface IEvolutionApiClient
{
    Task<Result> SendTextMessageAsync(string phoneNumber, string message, CancellationToken ct = default);
}
