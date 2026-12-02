using Microsoft.AspNetCore.Mvc;
using OrderAccumulator.Application.UseCases.RegistrarOrdem;

namespace OrderAccumulator.Api.Controllers;

[ApiController]
[Route("ordens")]
public sealed class OrdensController : ControllerBase
{
    private readonly RegistrarOrdemUseCase _useCase;

    public OrdensController(RegistrarOrdemUseCase useCase)
    {
        _useCase = useCase;
    }

    [HttpPost]
    public async Task<ActionResult<RegistrarOrdemResponse>> Registrar(
        [FromBody] RegistrarOrdemRequest request,
        CancellationToken ct)
    {
        var response = await _useCase.ExecuteAsync(request, ct);
        return Ok(response);
    }
}
