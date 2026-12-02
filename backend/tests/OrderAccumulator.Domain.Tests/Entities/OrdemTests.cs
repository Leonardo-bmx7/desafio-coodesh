using OrderAccumulator.Domain.Entities;
using OrderAccumulator.Domain.Enums;
using OrderAccumulator.Domain.Exceptions;

namespace OrderAccumulator.Domain.Tests.Entities
{
    public class OrdemTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(100_000)]
        public void Construtor_QuantidadeInvalida_DeveLancarDomainException(int quantidade)
        {
            Assert.Throws<DomainException>(() => new Ordem(Ativo.PETR4, Lado.Compra, quantidade, 10m));
        }

        [Theory]
        [InlineData(1)]
        [InlineData(99_999)]
        public void Construtor_QuantidadeNoLimite_DeveCriarOrdem(int quantidade)
        {
            // Act
            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, quantidade, 10m);

            // Assert
            Assert.Equal(quantidade, ordem.Quantidade);
        }

        public static TheoryData<decimal> PrecosInvalidos => new()
        {
            0m,
            -0.01m,
            1000m,
            999.991m,
            54.876m
        };

        [Theory]
        [MemberData(nameof(PrecosInvalidos))]
        public void Construtor_PrecoInvalido_DeveLancarDomainException(decimal preco)
        {
            Assert.Throws<DomainException>(() => new Ordem(Ativo.PETR4, Lado.Compra, 1, preco));
        }

        public static TheoryData<decimal> PrecosValidos => new()
        {            
            0.01m,            
            999.99m            
        };

        [Theory]
        [MemberData(nameof(PrecosValidos))]
        public void Construtor_PrecosValidos_DeveCriarOrdem(decimal preco)
        {
            // Act
            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, 1, preco);

            // Assert
            Assert.Equal(preco, ordem.Preco);
        }

        [Fact]
        public void Construtor_AtivoInvalido_DeveLancarDomainException()
        {
            Assert.Throws<DomainException>(() => new Ordem((Ativo)99, Lado.Compra, 1, 10m));
        }

        [Fact]
        public void Construtor_LadoInvalido_DeveLancarDomainException()
        {
            Assert.Throws<DomainException>(() => new Ordem(Ativo.PETR4, (Lado)99, 1, 10m));
        }


        [Fact]
        public void ValorComSinal_Compra_DeveSerPositivo()
        {
            // Arrange
            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, 100, 10m);

            // Act
            var valor = ordem.ValorComSinal;

            // Assert
            Assert.Equal(1000m, valor);
        }


        [Fact]
        public void ValorComSinal_Venda_DeveSerNegativo()
        {
            // Arrange
            var ordem = new Ordem(Ativo.PETR4, Lado.Venda, 100, 10m);

            // Act
            var valor = ordem.ValorComSinal;

            // Assert
            Assert.Equal(-1000m, valor);
        }

        [Fact]
        public void Construtor_DadosValidos_DeveCriarOrdem()
        {
            // Arrange & ACT
            var ordem = new Ordem(Ativo.VALE3, Lado.Venda, 100, 10m);

            // Assert
            Assert.Equal(Ativo.VALE3, ordem.Ativo);
            Assert.Equal(Lado.Venda, ordem.Lado);
            Assert.Equal(StatusOrdem.Pendente, ordem.Status);
            Assert.NotEqual(Guid.Empty, ordem.Id);
            Assert.Null(ordem.MotivoRejeicao);
        }
    }
}
