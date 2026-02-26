using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlanosSaude.Domain.Interfaces;
using PlanosSaude.Infrastructure.Contexts;
using PlanosSaude.Infrastructure.Repositories;

namespace PlanosSaude.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseInMemoryDatabase("PlanosSaudeDb"));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}