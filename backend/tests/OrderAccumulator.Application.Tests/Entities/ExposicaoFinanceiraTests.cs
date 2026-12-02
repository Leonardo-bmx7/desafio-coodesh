using OrderAccumulator.Domain.Entities;
using OrderAccumulator.Domain.Enums;
using OrderAccumulator.Domain.Exceptions;

namespace OrderAccumulator.Domain.Tests.Entities
{
    public class ExposicaoFinanceiraTests
    {


        [Fact]
        public void Construtor_AtivoInvalido_DeveLancarDomainException()
        {
            Assert.Throws<DomainException>(() => new ExposicaoFinanceira((Ativo)99));
        }

        [Fact]
        public void Construtor_AtivoValido_DeveIniciarComValorZero()
        {
            // Act
            var exposicao = new ExposicaoFinanceira(Ativo.VALE3);

            // Assert
            Assert.Equal(Ativo.VALE3, exposicao.Ativo);
            Assert.Equal(0m, exposicao.Valor);
        }



        [Fact]
        public void Processar_CompraDentroDoLimite_DeveAceitarEAumentarExposicao()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, 1_000, 50m); // +50.000

            // Act
            exposicao.Processar(ordem);

            // Assert
            Assert.Equal(StatusOrdem.Aceita, ordem.Status);
            Assert.Null(ordem.MotivoRejeicao);
            Assert.Equal(50_000m, exposicao.Valor);
        }

        [Fact]
        public void Processar_VendaDentroDoLimite_DeveAceitarEDiminuirExposicao()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            var ordem = new Ordem(Ativo.PETR4, Lado.Venda, 1_000, 50m); // -50.000

            // Act
            exposicao.Processar(ordem);

            // Assert
            Assert.Equal(StatusOrdem.Aceita, ordem.Status);
            Assert.Equal(-50_000m, exposicao.Valor);
        }

        [Fact]
        public void Processar_VariasOrdens_DeveSomarAsComprasESubtrairAsVenda()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);

            // Act
            exposicao.Processar(new Ordem(Ativo.PETR4, Lado.Compra, 1_000, 50m)); // +50.000
            exposicao.Processar(new Ordem(Ativo.PETR4, Lado.Compra, 2_000, 10m)); // +20.000
            exposicao.Processar(new Ordem(Ativo.PETR4, Lado.Venda, 500, 40m));    // -20.000

            // Assert
            Assert.Equal(50_000m, exposicao.Valor);
        }

        [Theory]
        [InlineData(Lado.Compra, 1_000_000)]
        [InlineData(Lado.Venda, -1_000_000)]
        public void Processar_ExatamenteNoLimite_DeveAceitar(Lado lado, int valorEsperado)
        {
            // Arrange: 10.000 x R$ 100,00 = R$ 1.000.000,00
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            var ordem = new Ordem(Ativo.PETR4, lado, 10_000, 100m);

            // Act
            exposicao.Processar(ordem);
            
            Assert.Equal(StatusOrdem.Aceita, ordem.Status);
            Assert.Equal(valorEsperado, exposicao.Valor);
        }

        [Fact]
        public void Processar_OrdemQueReduzExposicaoNoLimite_DeveAceitar()
        {
            // Arrange: exposição já está no limite
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            exposicao.Processar(new Ordem(Ativo.PETR4, Lado.Compra, 10_000, 100m)); // 1.000.000

            var venda = new Ordem(Ativo.PETR4, Lado.Venda, 1, 10m); // -10

            // Act
            exposicao.Processar(venda);

            // Assert: uma ordem que AFASTA do limite sempre pode entrar
            Assert.Equal(StatusOrdem.Aceita, venda.Status);
            Assert.Equal(999_990m, exposicao.Valor);
        }



        [Fact]
        public void Processar_CompraQueUltrapassaLimite_DeveRejeitarSemAlterarExposicao()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            exposicao.Processar(new Ordem(Ativo.PETR4, Lado.Compra, 10_000, 50m)); // 500.000

            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, 10_000, 60m); // +600.000 -> 1.100.000

            // Act
            exposicao.Processar(ordem);

            // Assert
            Assert.Equal(StatusOrdem.Rejeitada, ordem.Status);
            Assert.False(string.IsNullOrWhiteSpace(ordem.MotivoRejeicao));
            Assert.Equal(500_000m, exposicao.Valor);
        }

        [Fact]
        public void Processar_VendaQueUltrapassaLimite_DeveRejeitarSemAlterarExposicao()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            var ordem = new Ordem(Ativo.PETR4, Lado.Venda, 10_000, 100.01m); // -1.000.100

            // Act
            exposicao.Processar(ordem);

            // Assert
            Assert.Equal(StatusOrdem.Rejeitada, ordem.Status);
            Assert.Equal(0m, exposicao.Valor);
        }

        [Fact]
        public void Processar_UmCentavoAcimaDoLimite_DeveRejeitar()
        {
            // Arrange: exposição exatamente no limite
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            exposicao.Processar(new Ordem(Ativo.PETR4, Lado.Compra, 10_000, 100m)); // 1.000.000

            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, 1, 0.01m); // +0,01

            // Act
            exposicao.Processar(ordem);

            // Assert
            Assert.Equal(StatusOrdem.Rejeitada, ordem.Status);
            Assert.Equal(1_000_000m, exposicao.Valor);
        }

        [Fact]
        public void Processar_OrdemRejeitada_MensagemDeveInformarAtivoELimite()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, 20_000, 60m); // 1.200.000

            // Act
            exposicao.Processar(ordem);
           
            Assert.Contains("PETR4", ordem.MotivoRejeicao);
            Assert.Contains("1.000.000,00", ordem.MotivoRejeicao);
            Assert.Contains("1.200.000,00", ordem.MotivoRejeicao);
        }


        [Fact]
        public void Processar_OrdemDeOutroAtivo_DeveLancarDomainExceptionSemAlterarNada()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            var ordem = new Ordem(Ativo.VALE3, Lado.Compra, 100, 10m);

            // Act & Assert
            Assert.Throws<DomainException>(() => exposicao.Processar(ordem));
            Assert.Equal(0m, exposicao.Valor);
            Assert.Equal(StatusOrdem.Pendente, ordem.Status);
        }

        [Fact]
        public void Processar_MesmaOrdemDuasVezes_DeveLancarDomainExceptionEContarSoUmaVez()
        {
            // Arrange
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);
            var ordem = new Ordem(Ativo.PETR4, Lado.Compra, 1_000, 50m); // +50.000
            exposicao.Processar(ordem);

            // Act & Assert
            Assert.Throws<DomainException>(() => exposicao.Processar(ordem));
            Assert.Equal(50_000m, exposicao.Valor);
        }

        [Fact]
        public void Processar_OrdemNula_DeveLancarArgumentNullException()
        {
            var exposicao = new ExposicaoFinanceira(Ativo.PETR4);

            Assert.Throws<ArgumentNullException>(() => exposicao.Processar(null!));
        }
    }
}
