using Microsoft.EntityFrameworkCore;
using OrderAccumulator.Application.Abstractions;
using OrderAccumulator.Domain.Exceptions;

namespace OrderAccumulator.Infrastructure.Persistence;

public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly OrderAccumulatorDbContext _context;

    public EfUnitOfWork(OrderAccumulatorDbContext context)
    {
        _context = context;
    }

    public async Task<int> SalvarAlteracoesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcorrenciaException("Outra atualização concorrente alterou os dados lidos.", ex);
        }
    }

    public void DescartarAlteracoes() => _context.ChangeTracker.Clear();
}
