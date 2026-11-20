using back_end.src.PolicyHub.Application.Interfaces;
using back_end.src.PolicyHub.Application.Services;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Infrastructure.Repositories;

namespace back_end.src.PolicyHub.Helpers;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        return services;
    }
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        return services;
    }
}