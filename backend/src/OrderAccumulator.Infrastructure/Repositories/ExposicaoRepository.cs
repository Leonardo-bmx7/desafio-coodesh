using Microsoft.EntityFrameworkCore;
using OrderAccumulator.Application.Abstractions;
using OrderAccumulator.Domain.Entities;
using OrderAccumulator.Domain.Enums;
using OrderAccumulator.Infrastructure.Persistence;

namespace OrderAccumulator.Infrastructure.Repositories;

public sealed class ExposicaoRepository : IExposicaoRepository
{
    private readonly OrderAccumulatorDbContext _context;

    public ExposicaoRepository(OrderAccumulatorDbContext context)
    {
        _context = context;
    }

    public async Task<ExposicaoFinanceira> ObterPorAtivoAsync(Ativo ativo, CancellationToken ct = default) =>
        await _context.Exposicoes.SingleAsync(e => e.Ativo == ativo, ct);

    public Task AtualizarAsync(ExposicaoFinanceira exposicao, CancellationToken ct = default)
    {
        _context.Entry(exposicao).State = EntityState.Modified;
        return Task.CompletedTask;
    }
}
