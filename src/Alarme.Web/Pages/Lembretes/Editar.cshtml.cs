using Alarme.Domain.Enums;
using Alarme.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alarme.Web.Pages.Lembretes;

public class EditarModel(ILembreteRepository lembreteRepository) : PageModel
{
    [BindProperty]
    public Guid Id { get; set; }

    [BindProperty]
    public string Mensagem { get; set; } = string.Empty;

    [BindProperty]
    public TimeOnly Horario { get; set; }

    [BindProperty]
    public TipoRecorrencia TipoRecorrencia { get; set; }

    [BindProperty]
    public List<DiaDaSemana> DiasSelecionados { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken ct)
    {
        var lembrete = await lembreteRepository.GetByIdAsync(id, ct);
        if (lembrete is null)
        {
            return RedirectToPage("/Lembretes/Index");
        }

        Id = lembrete.Id;
        Mensagem = lembrete.Mensagem;
        Horario = lembrete.Horario;
        TipoRecorrencia = lembrete.TipoRecorrencia;
        DiasSelecionados = Enum.GetValues<DiaDaSemana>()
            .Where(d => d != DiaDaSemana.Nenhum && lembrete.DiasDaSemana.HasFlag(d))
            .ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        var lembrete = await lembreteRepository.GetByIdAsync(Id, ct);
        if (lembrete is null)
        {
            return RedirectToPage("/Lembretes/Index");
        }

        if (string.IsNullOrWhiteSpace(Mensagem))
        {
            ModelState.AddModelError(nameof(Mensagem), "Informe a mensagem.");
            return Page();
        }

        lembrete.Mensagem = Mensagem;
        lembrete.Horario = Horario;
        lembrete.TipoRecorrencia = TipoRecorrencia;
        lembrete.DiasDaSemana = DiasSelecionados.Aggregate(DiaDaSemana.Nenhum, (acumulado, dia) => acumulado | dia);

        await lembreteRepository.UpdateAsync(lembrete, ct);

        return RedirectToPage("/Lembretes/Index");
    }
}
