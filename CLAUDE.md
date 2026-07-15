# CLAUDE.md — Alarme

## Visão geral do produto

App pessoal de lembretes via WhatsApp. Envia mensagens em horários agendados (uma vez, diário
ou dias específicos da semana) pra um número fixo, via Evolution API. Uma página web (mesmo
processo) permite criar/editar/excluir lembretes, ativar/desativar sem excluir, e ver histórico
de disparos.

**Não recebe nada da Evolution API** — fluxo é unidirecional (só envia). Por isso não há
Api + Worker separados como em outros projetos WhatsApp da casa; um único processo hospeda
tanto a página web (Razor Pages) quanto o `BackgroundService` que verifica lembretes pendentes.

## Arquitetura

```
Alarme.slnx
src/
  Alarme.Web/            — ASP.NET Core: Razor Pages (CRUD lembretes, histórico, login)
                            + BackgroundService (verifica lembretes pendentes a cada minuto)
  Alarme.Domain/          — Entidades, enums, interfaces, Result<T>. Sem dependência de infra.
  Alarme.Infrastructure/  — EF Core (Npgsql), Repositories, HttpClient Evolution API.
```

Referências: `Web → Infrastructure → Domain`. Domain não referencia nada.

Padrão espelhado de `/Users/aryel/Documents/www/comprovantes-pix` (Evolution API client,
Result pattern, convenção de config) e `/Users/aryel/Documents/www/clinica/clinica-service`
(EF Core + Npgsql, Serilog, estilo de repositório 1-interface-1-classe).

## Decisões técnicas e o porquê

- **.NET 10, nullable habilitado, `TreatWarningsAsErrors`** — mesmo padrão dos outros projetos
  da casa (`Directory.Build.props`).
- **Banco**: mesma instância Postgres/Supabase do clinica-service, schema/tabelas novas
  (`Lembretes`, `LogsDisparo`). Não é banco separado — decisão do usuário pra evitar infra extra
  num projeto pessoal de baixo volume.
- **Sem camada Application separada** — diferente do clinica-service (que tem ~180 use-cases).
  Aqui a lógica de negócio é pequena o bastante pra caber direto em `Alarme.Web/Services` e
  nos repositórios de `Infrastructure`, sem indireção extra.
- **Agendador: `BackgroundService` + `PeriodicTimer` simples**, sem Quartz.NET/Hangfire.
  Recorrência (diário / dias da semana) é só comparação de campos a cada tick de 1 minuto —
  não justifica cron parsing, dashboard ou tabelas de storage de uma lib de jobs. Mesmo padrão
  do `ExpireBatchesJob` em clinica-service. Guard de "já disparei nesse ciclo" via
  `Lembrete.UltimoDisparoEm` evita duplicidade em restart.
- **Número de destino é fixo, só backend** (`Alarme__NumeroDestino` em config/env) — a página
  web nunca edita ou expõe esse valor, só mensagem/horário/recorrência do lembrete.
- **Autenticação: cookie simples**, usuário/senha fixos em config (`Auth__Username`,
  `Auth__PasswordHash`), sem tabela de usuário nem JWT — uso é só do dono do sistema.
- **Evolution API**: reaproveita o client de `comprovantes-pix`
  (`IEvolutionApiClient.SendTextMessageAsync`), mesma instância Evolution já rodando.
- **Logging**: Serilog (Console + File), mesmo padrão dos outros repos .NET da casa.

## Estado atual

Implementado: `AppDbContext` + migration inicial (`InitialCreate`), repositórios
(`LembreteRepository`, `LogDisparoRepository`), `EvolutionApiClient` real (`SendTextMessageAsync`),
`AgendadorService` (verifica recorrência/horário em fuso America/Sao_Paulo e dispara),
`LembreteSchedulerWorker` (`BackgroundService` + `PeriodicTimer` de 1 min), autenticação por
cookie (`Login.cshtml`, `PasswordHasher` PBKDF2-SHA256), Razor Pages de CRUD de lembretes
(`Lembretes/Index|Criar|Editar`) e histórico (`Historico/Index`). `dotnet build` e smoke test
(`dotnet run` + `/Login` e `/health` respondendo 200) verificados.

Lembrete do tipo "Uma vez" se auto-desativa (`Ativo = false`) após disparar com sucesso.

## Como rodar localmente

```bash
cd alarme
cp .env.example .env   # preencher ConnectionStrings, EvolutionApi, Alarme__NumeroDestino, Auth
dotnet build

# gerar Auth__PasswordHash a partir de uma senha em texto puro (só em Development):
dotnet run --project src/Alarme.Web &
curl "http://localhost:5000/dev/hash?senha=SUA_SENHA_AQUI"
# copiar o resultado para Auth__PasswordHash no .env / user-secrets

dotnet run --project src/Alarme.Web
```

Migrations:
```bash
dotnet ef migrations add NomeDaMigration --project src/Alarme.Infrastructure --startup-project src/Alarme.Web -o Persistence/Migrations
dotnet ef database update --project src/Alarme.Infrastructure --startup-project src/Alarme.Web
```
