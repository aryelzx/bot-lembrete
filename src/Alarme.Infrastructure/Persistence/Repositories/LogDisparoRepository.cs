using Alarme.Domain.Entities;
using Alarme.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Alarme.Infrastructure.Persistence.Repositories;

public class LogDisparoRepository(AppDbContext context) : ILogDisparoRepository
{
    public async Task<LogDisparo> AddAsync(LogDisparo log, CancellationToken ct = default)
    {
        context.LogsDisparo.Add(log);
        await context.SaveChangesAsync(ct);
        return log;
    }

    public async Task<IReadOnlyList<LogDisparo>> GetHistoricoAsync(int limite = 100, CancellationToken ct = default)
        => await context.LogsDisparo
            .OrderByDescending(l => l.DisparadoEm)
            .Take(limite)
            .ToListAsync(ct);
}
