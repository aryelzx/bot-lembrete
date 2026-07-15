namespace Alarme.Domain.Interfaces;

// Skeleton apenas — lógica de verificação/disparo de lembretes pendentes
// será implementada depois de validação da estrutura.
public interface IAgendadorService
{
    Task VerificarEDispararPendentesAsync(DateTimeOffset momento, CancellationToken ct = default);
}
