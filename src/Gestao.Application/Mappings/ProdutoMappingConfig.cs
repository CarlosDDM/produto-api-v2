
using Gestao.Application.DTOs.Produto;
using Gestao.Domain.Entities;
using Mapster;

namespace Gestao.Application.Mappings;

public sealed class ProdutoMappingConfig : IRegister
{
   
void IRegister.Register(TypeAdapterConfig config)
    {
        config.NewConfig<ProdutoCreateDTO, Produto>()
            .MapToConstructor(true);

        config.NewConfig<Produto, ProdutoGetDTO>();

        config.NewConfig<ProdutoPatchDTO, Produto>()
            .IgnoreNullValues(true);
    }
}
