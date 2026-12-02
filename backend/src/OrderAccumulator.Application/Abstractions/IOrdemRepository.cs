using OrderAccumulator.Domain.Entities;

namespace OrderAccumulator.Application.Abstractions;

public interface IOrdemRepository
{
    Task AdicionarAsync(Ordem ordem, CancellationToken ct = default);
}
