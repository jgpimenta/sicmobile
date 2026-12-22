using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Domain.Entities;
using System.Reflection;

namespace SicMobile.Api.Infrastructure.Data.Context;

public class SicMobileDbContext : DbContext
{
    public const string SequenciaNumeroSicmobile = "SeqNumeroSicmobile";

    public SicMobileDbContext(DbContextOptions<SicMobileDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Projeto> Projetos => Set<Projeto>();
    public DbSet<Instalacao> Instalacoes => Set<Instalacao>();
    public DbSet<Checklist> Checklists => Set<Checklist>();
    public DbSet<ChecklistExecutor> ChecklistExecutores => Set<ChecklistExecutor>();
    public DbSet<ItemChecklist> ItensChecklist => Set<ItemChecklist>();
    public DbSet<Vistoria> Vistorias => Set<Vistoria>();
    public DbSet<RespostaVistoria> RespostasVistoria => Set<RespostaVistoria>();
    public DbSet<FotoEvidencia> FotosEvidencia => Set<FotoEvidencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>(SequenciaNumeroSicmobile).StartsAt(1).IncrementsBy(1);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
