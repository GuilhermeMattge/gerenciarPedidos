using Application.Pedidos.CriarPedido;
using Domain.Interfaces;
using Infraestructure.ContextoBanco;
using Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infraestructure.InjecaoDependencia;

public static class InjecaoDependenciaInfra
{
    public static IServiceCollection AddInjecaoDependenciaInfra(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SQLite")!;

        services.AddDbContext<ContextoAplicacao>(options =>
            options.UseSqlite(connectionString));

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CriarPedidoCommand).Assembly));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}