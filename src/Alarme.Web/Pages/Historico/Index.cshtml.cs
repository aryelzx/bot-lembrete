using Alarme.Domain.Entities;
using Alarme.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Alarme.Web.Pages.Historico;

public class IndexModel(ILogDisparoRepository logDisparoRepository) : PageModel
{
    public IReadOnlyList<LogDisparo> Logs { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        Logs = await logDisparoRepository.GetHistoricoAsync(ct: ct);
    }
}
