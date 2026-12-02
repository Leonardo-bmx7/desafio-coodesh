using FluentValidation;
using OrderAccumulator.Domain.Enums;

namespace OrderAccumulator.Application.UseCases.RegistrarOrdem;

public sealed class RegistrarOrdemRequestValidator : AbstractValidator<RegistrarOrdemRequest>
{
    private static readonly string[] LadosValidos = ["C", "V"];

    public RegistrarOrdemRequestValidator()
    {
        RuleFor(r => r.Ativo)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O ativo é obrigatório.")
            .Must(ativo => Enum.TryParse<Ativo>(ativo, out _))
                .WithMessage(r => $"Ativo inválido: '{r.Ativo}'. Valores aceitos: {string.Join(", ", Enum.GetNames<Ativo>())}.");

        RuleFor(r => r.Lado)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O lado é obrigatório.")
            .Must(lado => LadosValidos.Contains(lado))
                .WithMessage(r => $"Lado inválido: '{r.Lado}'. Valores aceitos: C (compra) ou V (venda).");
    }
}
