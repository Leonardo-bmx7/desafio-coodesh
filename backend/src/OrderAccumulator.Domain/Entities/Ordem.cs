using OrderAccumulator.Domain.Enums;
using OrderAccumulator.Domain.Exceptions;

namespace OrderAccumulator.Domain.Entities
{
    public class Ordem
    {
        public Ordem(Ativo ativo, Lado lado, int quantidade, decimal preco)
        {

            if (quantidade <= 0 || quantidade > QuantidadeMaxima)
                throw new DomainException($"A quantidade deve estar entre 1 e {QuantidadeMaxima:N0}.");

            if (preco <= 0)
                throw new DomainException("O preço deve ser maior que zero!");

            if (preco > PrecoMaximo)
                throw new DomainException($"O preço não pode ser maior que {PrecoMaximo:N2}");

            if (decimal.Round(preco, 2) != preco)
                throw new DomainException("O valor deve ter no máximo duas casas decimais.");

            if (!Enum.IsDefined(ativo))
                throw new DomainException("Ativo inválido.");

            if (!Enum.IsDefined(lado))
                throw new DomainException("Lado inválido.");

            Id = Guid.NewGuid();
            DataHora = DateTime.UtcNow;
            Quantidade = quantidade;
            Preco = preco;
            Status = StatusOrdem.Pendente;
            Ativo = ativo;
            Lado = lado;
        }

        private Ordem()
        {

        }

        public const int QuantidadeMaxima = 99_999;
        public const decimal PrecoMaximo = 999.99m;
        public Guid Id { get; private set; }
        public Ativo Ativo { get; private set; }
        public Lado Lado { get; private set; }
        public int Quantidade { get; private set; }
        public decimal Preco { get; private set; }
        public DateTime DataHora { get; private set; }
        public StatusOrdem Status { get; private set; }
        public string? MotivoRejeicao { get; private set; }
        public decimal ValorComSinal => Lado == Lado.Compra ? Preco * Quantidade : -(Preco * Quantidade);


        internal void Aceitar()
        {
            GarantirPendente();
            Status = StatusOrdem.Aceita;
        }

        internal void Rejeitar(string motivo)
        {
            GarantirPendente();

            if (string.IsNullOrWhiteSpace(motivo))
                throw new DomainException("Motivo não pode ser vazio");

            Status = StatusOrdem.Rejeitada;
            MotivoRejeicao = motivo;
        }

        private void GarantirPendente()
        {
            if (Status != StatusOrdem.Pendente)
                throw new DomainException("A ordem já foi processada.");
        }
    }
}
