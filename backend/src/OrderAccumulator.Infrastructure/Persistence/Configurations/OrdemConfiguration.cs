using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderAccumulator.Domain.Entities;

namespace OrderAccumulator.Infrastructure.Persistence.Configurations;

public sealed class OrdemConfiguration : IEntityTypeConfiguration<Ordem>
{
    public void Configure(EntityTypeBuilder<Ordem> builder)
    {
        builder.ToTable("Ordens");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Ativo).IsRequired();
        builder.Property(o => o.Lado).IsRequired();
        builder.Property(o => o.Status).IsRequired();
        builder.Property(o => o.Quantidade).IsRequired();
        builder.Property(o => o.Preco).HasColumnType("decimal(9,2)").IsRequired();
        builder.Property(o => o.DataHora).IsRequired();
        builder.Property(o => o.MotivoRejeicao).HasMaxLength(500);
    }
}
