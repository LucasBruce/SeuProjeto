using Microsoft.Extensions.DependencyInjection;
using SeuProjeto.Core;

namespace SeuProjeto.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IProdutoRepository, ProdutoRepositoryFake>();
        return services;
    }
}
