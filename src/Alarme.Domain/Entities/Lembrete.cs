using Alarme.Domain.Enums;

namespace Alarme.Domain.Entities;

// Skeleton apenas — sem lógica de negócio (validação, factory, etc.) ainda.
public class Lembrete
{
    public Guid Id { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public TimeOnly Horario { get; set; }
    public TipoRecorrencia TipoRecorrencia { get; set; }
    public DiaDaSemana DiasDaSemana { get; set; }
    public bool Ativo { get; set; }
    public DateTimeOffset CriadoEm { get; set; }
    public DateTimeOffset? UltimoDisparoEm { get; set; }
}
