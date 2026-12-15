using Microsoft.EntityFrameworkCore;
using Sicgeo.Api.Domain.Entities;
using System.Reflection;

namespace Sicgeo.Api.Infrastructure.Data.Context;

public class SicgeoDbContext : DbContext
{
    public SicgeoDbContext(DbContextOptions<SicgeoDbContext> options) : base(options) { }

    public DbSet<Entidade> Entidades => Set<Entidade>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<VinculoEntidadeUsuario> VinculosEntidadeUsuario => Set<VinculoEntidadeUsuario>();
    public DbSet<Projeto> Projetos => Set<Projeto>();
    public DbSet<Instalacao> Instalacoes => Set<Instalacao>();
    public DbSet<Checklist> Checklists => Set<Checklist>();
    public DbSet<ItemChecklist> ItensChecklist => Set<ItemChecklist>();
    public DbSet<RespostaVistoria> RespostasVistoria => Set<RespostaVistoria>();
    public DbSet<FotoEvidencia> FotosEvidencia => Set<FotoEvidencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
