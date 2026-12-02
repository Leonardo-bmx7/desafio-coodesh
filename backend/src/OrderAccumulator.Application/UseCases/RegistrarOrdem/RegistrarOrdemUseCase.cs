using System.Diagnostics;
using FluentValidation;
using OrderAccumulator.Application.Abstractions;
using OrderAccumulator.Domain.Entities;
using OrderAccumulator.Domain.Enums;
using OrderAccumulator.Domain.Exceptions;

namespace OrderAccumulator.Application.UseCases.RegistrarOrdem;

public sealed class RegistrarOrdemUseCase
{
    private const int MaxTentativas = 3;

    private readonly IExposicaoRepository _exposicoes;
    private readonly IOrdemRepository _ordens;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<RegistrarOrdemRequest> _validator;

    public RegistrarOrdemUseCase(
        IExposicaoRepository exposicoes,
        IOrdemRepository ordens,
        IUnitOfWork unitOfWork,
        IValidator<RegistrarOrdemRequest> validator)
    {
        _exposicoes = exposicoes;
        _ordens = ordens;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<RegistrarOrdemResponse> ExecuteAsync(RegistrarOrdemRequest request, CancellationToken ct = default)
    {
        var validacao = await _validator.ValidateAsync(request, ct);
        if (!validacao.IsValid)
            return RegistrarOrdemResponse.ComoErro(0m, validacao.Errors[0].ErrorMessage);

        var ativo = Enum.Parse<Ativo>(request.Ativo);
        var lado = request.Lado == "C" ? Lado.Compra : Lado.Venda;

        for (var tentativa = 1; tentativa <= MaxTentativas; tentativa++)
        {
            var exposicao = await _exposicoes.ObterPorAtivoAsync(ativo, ct);

            Ordem ordem;
            try
            {
                ordem = new Ordem(ativo, lado, request.Quantidade, request.Preco);
            }
            catch (DomainException ex)
            {
                // Erro de entrada do usuário (quantidade/preço fora da faixa) — reportar, não propagar.
                return RegistrarOrdemResponse.ComoErro(exposicao.Valor, ex.Message);
            }

            try
            {
                // A partir daqui, qualquer DomainException (ativo incompatível, ordem já processada)
                // é um bug nosso, não um erro de quem chamou — deve subir, não virar "rejeitada".
                exposicao.Processar(ordem);

                await _ordens.AdicionarAsync(ordem, ct);
                await _exposicoes.AtualizarAsync(exposicao, ct);
                await _unitOfWork.SalvarAlteracoesAsync(ct);

                return ordem.Status == StatusOrdem.Aceita
                    ? RegistrarOrdemResponse.ComoSucesso(exposicao.Valor)
                    : RegistrarOrdemResponse.ComoErro(exposicao.Valor, ordem.MotivoRejeicao!);
            }
            catch (ConcorrenciaException ex)
            {
                if (tentativa == MaxTentativas)
                    throw new InvalidOperationException("Não foi possível registrar a ordem após várias tentativas.", ex);

                // Outra ordem do mesmo ativo foi gravada no meio do caminho:
                // descarta o que está em memória e tenta de novo com dados frescos.
                _unitOfWork.DescartarAlteracoes();
            }
        }

        throw new UnreachableException();
    }
}
