using OrderAccumulator.Domain.Entities;
using OrderAccumulator.Domain.Enums;

namespace OrderAccumulator.Application.Abstractions;

public interface IExposicaoRepository
{
    Task<ExposicaoFinanceira> ObterPorAtivoAsync(Ativo ativo, CancellationToken ct = default);

    /// <summary>
    /// Marca a exposição para ser persistida, mesmo quando nenhuma propriedade mudou (ordem rejeitada) —
    /// garante que o RowVersion seja conferido no SaveChanges, para que uma decisão baseada em leitura
    /// desatualizada seja detectada como conflito de concorrência em vez de passar em silêncio.
    /// </summary>
    Task AtualizarAsync(ExposicaoFinanceira exposicao, CancellationToken ct = default);
}
