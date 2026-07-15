using Alarme.Domain.Entities;
using Alarme.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alarme.Web.Pages.Lembretes;

public class IndexModel(ILembreteRepository lembreteRepository) : PageModel
{
    public IReadOnlyList<Lembrete> Lembretes { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        Lembretes = await lembreteRepository.GetAllAsync(ct);
    }

    public async Task<IActionResult> OnPostToggleAtivoAsync(Guid id, CancellationToken ct)
    {
        var lembrete = await lembreteRepository.GetByIdAsync(id, ct);
        if (lembrete is not null)
        {
            lembrete.Ativo = !lembrete.Ativo;
            await lembreteRepository.UpdateAsync(lembrete, ct);
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, CancellationToken ct)
    {
        await lembreteRepository.DeleteAsync(id, ct);
        return RedirectToPage();
    }
}
