using Alarme.Domain.Interfaces;

namespace Alarme.Web.Services;

public sealed partial class LembreteSchedulerWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<LembreteSchedulerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
        do
        {
            await VerificarPendentesAsync(stoppingToken);
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task VerificarPendentesAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var agendador = scope.ServiceProvider.GetRequiredService<IAgendadorService>();
            await agendador.VerificarEDispararPendentesAsync(DateTimeOffset.UtcNow, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Log.FalhaNaVerificacao(logger, ex);
        }
    }

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Error, Message = "Falha ao verificar lembretes pendentes")]
        internal static partial void FalhaNaVerificacao(ILogger logger, Exception ex);
    }
}
