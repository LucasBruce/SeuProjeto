using Microsoft.Extensions.DependencyInjection;

namespace SeuProjeto.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        // Adicione serviços do Core aqui
        return services;
    }
}
