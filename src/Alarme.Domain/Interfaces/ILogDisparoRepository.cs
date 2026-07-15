using Alarme.Domain.Entities;

namespace Alarme.Domain.Interfaces;

// Skeleton apenas — assinaturas sem implementação.
public interface ILogDisparoRepository
{
    Task<LogDisparo> AddAsync(LogDisparo log, CancellationToken ct = default);
    Task<IReadOnlyList<LogDisparo>> GetHistoricoAsync(int limite = 100, CancellationToken ct = default);
}
