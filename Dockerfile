# ── Build ───────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore (camada cacheada — copia só csproj/props/sln primeiro)
COPY Directory.Build.props Alarme.slnx ./
COPY src/Alarme.Domain/Alarme.Domain.csproj src/Alarme.Domain/
COPY src/Alarme.Infrastructure/Alarme.Infrastructure.csproj src/Alarme.Infrastructure/
COPY src/Alarme.Web/Alarme.Web.csproj src/Alarme.Web/
RUN dotnet restore src/Alarme.Web/Alarme.Web.csproj

# Build + publish
COPY . .
RUN dotnet publish src/Alarme.Web/Alarme.Web.csproj -c Release -o /app/publish --no-restore

# ── Runtime ─────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# curl -> healthcheck; libgssapi-krb5-2 -> silencia erro do Npgsql (GSSAPI)
RUN apt-get update \
 && apt-get install -y --no-install-recommends curl libgssapi-krb5-2 \
 && rm -rf /var/lib/apt/lists/*

# aspnet:10 roda como usuário não-root "app"; garantir dirs graváveis
RUN mkdir -p /app/logs /home/app/.aspnet/DataProtection-Keys \
 && chown -R app:app /app /home/app/.aspnet
USER app

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

COPY --from=build --chown=app:app /app/publish .

ENTRYPOINT ["dotnet", "Alarme.Web.dll"]
