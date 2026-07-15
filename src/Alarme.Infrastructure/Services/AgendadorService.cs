using Alarme.Domain.Entities;
using Alarme.Domain.Enums;
using Alarme.Domain.Interfaces;
using Alarme.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Alarme.Infrastructure.Services;

public sealed partial class AgendadorService(
    ILembreteRepository lembreteRepository,
    ILogDisparoRepository logDisparoRepository,
    IEvolutionApiClient evolutionApiClient,
    IOptions<AlarmeOptions> alarmeOptions,
    ILogger<AgendadorService> logger) : IAgendadorService
{
    // Fuso fixo — servidor roda em UTC (container Docker); lembretes são pensados em horário de Brasília.
    private static readonly TimeZoneInfo FusoBrasil = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public async Task VerificarEDispararPendentesAsync(DateTimeOffset momento, CancellationToken ct = default)
    {
        var momentoLocal = TimeZoneInfo.ConvertTime(momento, FusoBrasil).DateTime;

        var lembretes = await lembreteRepository.GetAtivosAsync(ct);

        foreach (var lembrete in lembretes)
        {
            if (DeveDispararAgora(lembrete, momentoLocal))
            {
                await DispararAsync(lembrete, momento, ct);
            }
        }
    }

    private static bool DeveDispararAgora(Lembrete lembrete, DateTime momentoLocal)
    {
        if (lembrete.Horario.Hour != momentoLocal.Hour || lembrete.Horario.Minute != momentoLocal.Minute)
        {
            return false;
        }

        if (JaDisparouNesteMinuto(lembrete, momentoLocal))
        {
            return false;
        }

        return lembrete.TipoRecorrencia switch
        {
            TipoRecorrencia.Unico => true,
            TipoRecorrencia.Diario => true,
            TipoRecorrencia.DiasDaSemana => lembrete.DiasDaSemana.HasFlag(ParaFlag(momentoLocal.DayOfWeek)),
            _ => false,
        };
    }

    private static bool JaDisparouNesteMinuto(Lembrete lembrete, DateTime momentoLocal)
    {
        if (lembrete.UltimoDisparoEm is not { } ultimo)
        {
            return false;
        }

        var ultimoLocal = TimeZoneInfo.ConvertTime(ultimo, FusoBrasil).DateTime;
        return ultimoLocal.Date == momentoLocal.Date
            && ultimoLocal.Hour == momentoLocal.Hour
            && ultimoLocal.Minute == momentoLocal.Minute;
    }

    private static DiaDaSemana ParaFlag(DayOfWeek dia) => dia switch
    {
        DayOfWeek.Sunday => DiaDaSemana.Domingo,
        DayOfWeek.Monday => DiaDaSemana.Segunda,
        DayOfWeek.Tuesday => DiaDaSemana.Terca,
        DayOfWeek.Wednesday => DiaDaSemana.Quarta,
        DayOfWeek.Thursday => DiaDaSemana.Quinta,
        DayOfWeek.Friday => DiaDaSemana.Sexta,
        DayOfWeek.Saturday => DiaDaSemana.Sabado,
        _ => DiaDaSemana.Nenhum,
    };

    private async Task DispararAsync(Lembrete lembrete, DateTimeOffset momento, CancellationToken ct)
    {
        var resultado = await evolutionApiClient.SendTextMessageAsync(
            alarmeOptions.Value.NumeroDestino, lembrete.Mensagem, ct);

        lembrete.UltimoDisparoEm = momento;
        if (lembrete.TipoRecorrencia == TipoRecorrencia.Unico && resultado.IsSuccess)
        {
            lembrete.Ativo = false;
        }
        await lembreteRepository.UpdateAsync(lembrete, ct);

        await logDisparoRepository.AddAsync(new LogDisparo
        {
            Id = Guid.NewGuid(),
            LembreteId = lembrete.Id,
            MensagemEnviada = lembrete.Mensagem,
            DisparadoEm = momento,
            Sucesso = resultado.IsSuccess,
            ErroDetalhe = resultado.IsSuccess ? null : resultado.Error,
        }, ct);

        if (resultado.IsSuccess)
        {
            Log.Disparado(logger, lembrete.Id);
        }
        else
        {
            Log.FalhaAoDisparar(logger, lembrete.Id, resultado.Error!);
        }
    }

    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Information, Message = "Lembrete {LembreteId} disparado com sucesso")]
        internal static partial void Disparado(ILogger logger, Guid lembreteId);

        [LoggerMessage(Level = LogLevel.Error, Message = "Falha ao disparar lembrete {LembreteId}: {Erro}")]
        internal static partial void FalhaAoDisparar(ILogger logger, Guid lembreteId, string erro);
    }
}
