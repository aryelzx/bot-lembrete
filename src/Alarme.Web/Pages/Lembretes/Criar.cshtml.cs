using Alarme.Domain.Entities;
using Alarme.Domain.Enums;
using Alarme.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alarme.Web.Pages.Lembretes;

public class CriarModel(ILembreteRepository lembreteRepository) : PageModel
{
    [BindProperty]
    public string Mensagem { get; set; } = string.Empty;

    [BindProperty]
    public TimeOnly Horario { get; set; } = new(8, 0);

    [BindProperty]
    public TipoRecorrencia TipoRecorrencia { get; set; } = TipoRecorrencia.Diario;

    [BindProperty]
    public List<DiaDaSemana> DiasSelecionados { get; set; } = [];

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Mensagem))
        {
            ModelState.AddModelError(nameof(Mensagem), "Informe a mensagem.");
            return Page();
        }

        var dias = DiasSelecionados.Aggregate(DiaDaSemana.Nenhum, (acumulado, dia) => acumulado | dia);

        var lembrete = new Lembrete
        {
            Id = Guid.NewGuid(),
            Mensagem = Mensagem,
            Horario = Horario,
            TipoRecorrencia = TipoRecorrencia,
            DiasDaSemana = dias,
            Ativo = true,
            CriadoEm = DateTimeOffset.UtcNow,
        };

        await lembreteRepository.AddAsync(lembrete, ct);

        return RedirectToPage("/Lembretes/Index");
    }
}
