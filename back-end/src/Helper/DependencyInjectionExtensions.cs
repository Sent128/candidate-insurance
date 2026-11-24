using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Interfaces;
using back_end.src.PolicyHub.Application.Services;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Infrastructure.Repositories;
using FluentValidation;

namespace back_end.src.Helper;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IPoliciesRepository, PoliciesRepository>();
        return services;
    }
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IPoliciesService, PoliciesService>();
        return services;
    }
}