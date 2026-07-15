using Alarme.Domain.Entities;
using Alarme.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Alarme.Infrastructure.Persistence.Repositories;

public class LembreteRepository(AppDbContext context) : ILembreteRepository
{
    public async Task<Lembrete?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Lembretes.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Lembrete>> GetAllAsync(CancellationToken ct = default)
        => await context.Lembretes.OrderBy(l => l.Horario).ToListAsync(ct);

    public async Task<IReadOnlyList<Lembrete>> GetAtivosAsync(CancellationToken ct = default)
        => await context.Lembretes.Where(l => l.Ativo).ToListAsync(ct);

    public async Task<Lembrete> AddAsync(Lembrete lembrete, CancellationToken ct = default)
    {
        context.Lembretes.Add(lembrete);
        await context.SaveChangesAsync(ct);
        return lembrete;
    }

    public async Task UpdateAsync(Lembrete lembrete, CancellationToken ct = default)
    {
        context.Lembretes.Update(lembrete);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await context.Lembretes.Where(l => l.Id == id).ExecuteDeleteAsync(ct);
    }
}
