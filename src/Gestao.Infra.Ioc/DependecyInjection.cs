using Gestao.Application.Interfaces;
using Gestao.Application.Mappings;
using Gestao.Application.Services;
using Gestao.Domain.Interfaces;
using Gestao.Infra.Data.Context;
using Gestao.Infra.Data.Repositories;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Gestao.Infra.Ioc;

public static class DependecyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DB Context
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"), sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
            });
        });

        // Repositórios
        services.AddScoped<IProdutoRepository, ProdutoRepository>();

        //Mapper
        var mapsterConfig = TypeAdapterConfig.GlobalSettings;
        mapsterConfig.Scan(Assembly.GetAssembly(typeof(ProdutoMappingConfig))!);
        mapsterConfig.Compile();

        services.AddSingleton(mapsterConfig);
        services.AddScoped<IMapper, ServiceMapper>();

        //Serviços da aplicação
        services.AddScoped<IProdutoService, ProdutoService>();

        return services;
    }
}
