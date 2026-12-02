using Microsoft.EntityFrameworkCore;
using OrderAccumulator.Domain.Entities;

namespace OrderAccumulator.Infrastructure.Persistence;

public sealed class OrderAccumulatorDbContext : DbContext
{
    public OrderAccumulatorDbContext(DbContextOptions<OrderAccumulatorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ordem> Ordens => Set<Ordem>();
    public DbSet<ExposicaoFinanceira> Exposicoes => Set<ExposicaoFinanceira>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderAccumulatorDbContext).Assembly);
    }
}
