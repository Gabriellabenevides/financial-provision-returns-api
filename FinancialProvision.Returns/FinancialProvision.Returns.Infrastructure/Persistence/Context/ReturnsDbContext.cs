using FinancialProvision.Returns.Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialProvision.Returns.Infrastructure.Persistence.Context;

public class ReturnsDbContext : DbContext
{
    public ReturnsDbContext(DbContextOptions<ReturnsDbContext> options) : base(options)
    {
    }

    public DbSet<Devolucao> Devolucoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ReturnsDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}