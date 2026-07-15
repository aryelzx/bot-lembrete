namespace Alarme.Domain.Entities;

// Skeleton apenas — sem lógica de negócio ainda.
public class LogDisparo
{
    public Guid Id { get; set; }
    public Guid LembreteId { get; set; }
    public string MensagemEnviada { get; set; } = string.Empty;
    public DateTimeOffset DisparadoEm { get; set; }
    public bool Sucesso { get; set; }
    public string? ErroDetalhe { get; set; }
}
