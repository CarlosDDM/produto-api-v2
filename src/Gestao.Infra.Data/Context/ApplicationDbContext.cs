using Gestao.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gestao.Infra.Data.Context;

public class ApplicationDbContext : DbContext
{
    public DbSet<Produto> Produto { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
