using Alarme.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alarme.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Lembrete> Lembretes => Set<Lembrete>();
    public DbSet<LogDisparo> LogsDisparo => Set<LogDisparo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Lembrete>(entity =>
        {
            entity.Property(l => l.Mensagem).IsRequired().HasMaxLength(2000);
            entity.Property(l => l.TipoRecorrencia).HasConversion<string>().HasMaxLength(20);
            entity.Property(l => l.DiasDaSemana).HasConversion<int>();
        });

        modelBuilder.Entity<LogDisparo>(entity =>
        {
            entity.Property(l => l.MensagemEnviada).IsRequired().HasMaxLength(2000);
            entity.HasIndex(l => l.LembreteId);
        });
    }
}
