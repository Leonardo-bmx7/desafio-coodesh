using OrderAccumulator.Domain.Exceptions;

namespace OrderAccumulator.Application.Abstractions;

public interface IUnitOfWork
{
    /// <summary>Lança <see cref="ConcorrenciaException"/> em caso de conflito otimista de concorrência.</summary>
    Task<int> SalvarAlteracoesAsync(CancellationToken ct = default);

    void DescartarAlteracoes();
}
