using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderAccumulator.Domain.Entities;
using OrderAccumulator.Domain.Enums;

namespace OrderAccumulator.Infrastructure.Persistence.Configurations;

public sealed class ExposicaoFinanceiraConfiguration : IEntityTypeConfiguration<ExposicaoFinanceira>
{
    public void Configure(EntityTypeBuilder<ExposicaoFinanceira> builder)
    {
        builder.ToTable("ExposicoesFinanceiras");

        builder.HasKey(e => e.Ativo);

        builder.Property(e => e.Valor).HasColumnType("decimal(9,2)").IsRequired();

        // Token de concorrência só na Infrastructure: o domínio não precisa saber que isso existe.
        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder.HasData(
            new ExposicaoFinanceira(Ativo.PETR4),
            new ExposicaoFinanceira(Ativo.VALE3),
            new ExposicaoFinanceira(Ativo.VIIA4));
    }
}
