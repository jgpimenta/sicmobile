using Microsoft.EntityFrameworkCore;
using SicMobile.Api.Domain.Entities;
using System.Reflection;

namespace SicMobile.Api.Infrastructure.Data.Context;

public class SicMobileDbContext : DbContext
{
    public SicMobileDbContext(DbContextOptions<SicMobileDbContext> options) : base(options) { }

    public DbSet<Entidade> Entidades => Set<Entidade>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<VinculoEntidadeUsuario> VinculosEntidadeUsuario => Set<VinculoEntidadeUsuario>();
    public DbSet<Projeto> Projetos => Set<Projeto>();
    public DbSet<Instalacao> Instalacoes => Set<Instalacao>();
    public DbSet<Checklist> Checklists => Set<Checklist>();
    public DbSet<ItemChecklist> ItensChecklist => Set<ItemChecklist>();
    public DbSet<Vistoria> Vistorias => Set<Vistoria>();
    public DbSet<RespostaVistoria> RespostasVistoria => Set<RespostaVistoria>();
    public DbSet<FotoEvidencia> FotosEvidencia => Set<FotoEvidencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
