using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OrderAccumulator.Application.UseCases.RegistrarOrdem;

namespace OrderAccumulator.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<RegistrarOrdemRequestValidator>();
        services.AddScoped<RegistrarOrdemUseCase>();

        return services;
    }
}
