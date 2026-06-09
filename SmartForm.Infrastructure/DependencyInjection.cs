using SmartForm.Core.Interfaces;
using SmartForm.Infrastructure.Data;
using SmartForm.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SmartForm.Infrastructure;

// Static class for registering Infrastructure layer dependencies
public static class DependencyInjection
{
    // Extension method to add Infrastructure services to the DI container
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Register ApplicationDbContext with SQL Server provider
        services.AddDbContext<SmartFormDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Register FormService for form-related business operations
        services.AddScoped<IDynamicFormService, DynamicFormService>();

        // Register AuthService for authentication and JWT handling
        services.AddScoped<IAuthenticationService, AuthService>();

        // Return the configured service collection
        return services;
    }
}