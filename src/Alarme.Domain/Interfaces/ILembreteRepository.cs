using Alarme.Domain.Entities;

namespace Alarme.Domain.Interfaces;

// Skeleton apenas — assinaturas sem implementação.
public interface ILembreteRepository
{
    Task<Lembrete?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Lembrete>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Lembrete>> GetAtivosAsync(CancellationToken ct = default);
    Task<Lembrete> AddAsync(Lembrete lembrete, CancellationToken ct = default);
    Task UpdateAsync(Lembrete lembrete, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
