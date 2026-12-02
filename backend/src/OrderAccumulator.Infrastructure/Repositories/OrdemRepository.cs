using OrderAccumulator.Application.Abstractions;
using OrderAccumulator.Domain.Entities;
using OrderAccumulator.Infrastructure.Persistence;

namespace OrderAccumulator.Infrastructure.Repositories;

public sealed class OrdemRepository : IOrdemRepository
{
    private readonly OrderAccumulatorDbContext _context;

    public OrdemRepository(OrderAccumulatorDbContext context)
    {
        _context = context;
    }

    public Task AdicionarAsync(Ordem ordem, CancellationToken ct = default)
    {
        _context.Ordens.Add(ordem);
        return Task.CompletedTask;
    }
}
