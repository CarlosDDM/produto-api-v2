using Gestao.Application.DTOs.Produto;
using Gestao.Domain.Entities;
using Gestao.Domain.Enums;
using Gestao.UnitTests.Factory;
using MapsterMapper;

namespace Gestao.UnitTests.Application.Mappings;

public class ProdutoMappingConfigTests
{
    private const string NameValido = "Produto Teste";
    private const decimal UnitPriceValido = 10.0m;
    private const ProdutoType TypeValido = ProdutoType.Material;

    private readonly IMapper _mapper = MapperFactory.Criar();

    [Fact]
    public void ProdutoCreateDTO_DeveMapearParaProdutoUsandoOConstrutor()
    {
        var dto = new ProdutoCreateDTO
        {
            Name = NameValido,
            Type = TypeValido,
            UnitPrice = UnitPriceValido
        };

        var produto = _mapper.Map<Produto>(dto);

        Assert.Equal(NameValido, produto.Name);
        Assert.Equal(TypeValido, produto.Type);
        Assert.Equal(UnitPriceValido, produto.UnitPrice);
        Assert.NotEqual(default, produto.CreatedAt);
        Assert.Null(produto.UpdatedAt);
    }

    [Fact]
    public void Produto_DeveMapearParaProdutoGetDTO()
    {
        var produto = new Produto(NameValido, TypeValido, UnitPriceValido);

        var dto = _mapper.Map<ProdutoGetDTO>(produto);

        Assert.Equal(produto.Id, dto.Id);
        Assert.Equal(NameValido, dto.Name);
        Assert.Equal(TypeValido, dto.Type);
        Assert.Equal(UnitPriceValido, dto.UnitPrice);
    }

    [Fact]
    public void Produto_DeveMapearParaUmaListaDeProdutoGetDTO()
    {
        var produtos = new List<Produto>
        {
            new Produto(NameValido, TypeValido, UnitPriceValido),
            new Produto("Outro Produto", ProdutoType.Servico, 20.0m)
        };

        var dtos = _mapper.Map<List<ProdutoGetDTO>>(produtos);

        Assert.Equal(produtos.Count, dtos.Count);
        for (int i = 0; i < produtos.Count; i++)
        {
            Assert.Equal(produtos[i].Id, dtos[i].Id);
            Assert.Equal(produtos[i].Name, dtos[i].Name);
            Assert.Equal(produtos[i].Type, dtos[i].Type);
            Assert.Equal(produtos[i].UnitPrice, dtos[i].UnitPrice);
        }
    }

    [Fact]
    public void ProdutoPatchDTO_ComTodosOsCampos_DeveMapearParaProduto()
    {
        var patch = new ProdutoPatchDTO
        {
            Name = "Nome Novo",
            Type = ProdutoType.Servico,
            UnitPrice = 99.90m
        };

        var produto = _mapper.Map<Produto>(patch);

        Assert.Equal("Nome Novo", produto.Name);
        Assert.Equal(ProdutoType.Servico, produto.Type);
        Assert.Equal(99.90m, produto.UnitPrice);
    }

    [Fact]
    public void ProdutoPatchDTO_ComCamposNulos_DeveDeixarOsCamposNoDefault()
    {
        var patch = new ProdutoPatchDTO
        {
            Name = null,
            Type = null,
            UnitPrice = 99.90m
        };

        var produto = _mapper.Map<Produto>(patch);

        Assert.Null(produto.Name);
        Assert.Equal(default, produto.Type);
        Assert.Equal(99.90m, produto.UnitPrice);
    }
}
