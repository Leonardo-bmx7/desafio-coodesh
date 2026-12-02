namespace OrderAccumulator.Application.UseCases.RegistrarOrdem;

public sealed record RegistrarOrdemResponse(bool Sucesso, decimal ExposicaoAtual, string? MsgErro)
{
    public static RegistrarOrdemResponse ComoSucesso(decimal exposicaoAtual) =>
        new(true, exposicaoAtual, null);

    public static RegistrarOrdemResponse ComoErro(decimal exposicaoAtual, string mensagem) =>
        new(false, exposicaoAtual, mensagem);
}
