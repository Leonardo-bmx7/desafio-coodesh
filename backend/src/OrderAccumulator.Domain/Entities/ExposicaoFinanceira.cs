using OrderAccumulator.Domain.Enums;
using OrderAccumulator.Domain.Exceptions;
using System.Globalization;
using System.Net.NetworkInformation;

namespace OrderAccumulator.Domain.Entities
{
    public class ExposicaoFinanceira
    {
        public const decimal Limite = 1_000_000m;
        private static readonly CultureInfo PtBr = new("pt-BR");

        public ExposicaoFinanceira(Ativo ativo)
        {
            if (!Enum.IsDefined(ativo))
                throw new DomainException("Ativo inválido.");

            Ativo = ativo;
            Valor = 0;
        }

        private ExposicaoFinanceira()
        {

        }

        public Ativo Ativo { get; private set; }
        public decimal Valor { get; private set; }

        public void Processar(Ordem ordem)
        {
            ArgumentNullException.ThrowIfNull(ordem);

            if (ordem.Ativo != Ativo)
                throw new DomainException(
                    $"A ordem de {ordem.Ativo} não pode ser processada na exposição de {Ativo}.");

            // Simulação
            var novoValor = Valor + ordem.ValorComSinal;

            // Se Passar do limite, rejeita e sai sem mexer no Valor
            if (Math.Abs(novoValor) > Limite)
            {
                ordem.Rejeitar(string.Create(PtBr,
                    $"Ordem rejeitada: a exposição de {Ativo} iria de {Valor:N2} para {novoValor:N2}, " +
                    $"ultrapassando o limite de {Limite:N2}."));
                return;
            }

            // Dentro do limite: aceita e atualiza
            ordem.Aceitar();
            Valor = novoValor;
        }
    }
}
