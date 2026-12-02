namespace OrderAccumulator.Application.UseCases.RegistrarOrdem;

public sealed record RegistrarOrdemRequest(
    string Ativo,
    string Lado,
    int Quantidade,
    decimal Preco);
