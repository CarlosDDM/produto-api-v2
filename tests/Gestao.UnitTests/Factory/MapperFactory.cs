using Gestao.Application.Mappings;
using Mapster;
using MapsterMapper;

namespace Gestao.UnitTests.Factory;

internal static class MapperFactory
{
    /// <summary>
    /// Monta um mapper isolado a partir dos IRegister do assembly de Application,
    /// espelhando o Scan que o DependecyInjection faz em produção — mas sem tocar
    /// no TypeAdapterConfig.GlobalSettings, que é estático e compartilhado entre testes.
    /// </summary>
    public static IMapper Criar()
    {
        var config = new TypeAdapterConfig();
        config.Scan(typeof(ProdutoMappingConfig).Assembly);
        return new Mapper(config);
    }
}
