using Gestao.Application.DTOs.Produto;
using Gestao.Application.Services;
using Gestao.Domain.Entities;
using Gestao.Domain.Enums;
using Gestao.Domain.Interfaces;
using Gestao.Domain.Pagination;
using Gestao.UnitTests.Factory;
using NSubstitute;

namespace Gestao.UnitTests.Application.Services;

public class ProdutoServiceTests
{
    private readonly IProdutoRepository _repository;
    private readonly ProdutoService _service;
    private readonly CancellationToken _cancellationToken;

    private const string NameValido = "Produto Teste";
    private const decimal UnitPriceValido = 10.0m;
    private const ProdutoType TypeValido = ProdutoType.Material;

    public ProdutoServiceTests()
    {
        _repository = Substitute.For<IProdutoRepository>();
        _service = new ProdutoService(_repository, MapperFactory.Criar());
        _cancellationToken = new CancellationTokenSource().Token;
    }

    [Fact]
    public async Task CreateAsync_ComDtoValido_DevePersistirERetornarODto()
    {
        var dto = new ProdutoCreateDTO
        {
            Name = NameValido,
            Type = TypeValido,
            UnitPrice = UnitPriceValido
        };

        _repository
            .CreateAsync(Arg.Any<Produto>(), Arg.Any<CancellationToken>())
            .Returns<Produto>(call => call.Arg<Produto>()!);

        var result = await _service.CreateAsync(dto, _cancellationToken);

        await _repository.Received(1).CreateAsync(
            Arg.Is<Produto>(p =>
                p!.Name == NameValido &&
                p.Type == TypeValido &&
                p.UnitPrice == UnitPriceValido),
            _cancellationToken);

        Assert.Equal(NameValido, result.Name);
        Assert.Equal(TypeValido, result.Type);
        Assert.Equal(UnitPriceValido, result.UnitPrice);
    }

    [Fact]
    public async Task FindAllAsync_ComResultados_DeveMapearOsItens()
    {
        var produtos = new List<Produto>
    {
        new(NameValido, TypeValido, UnitPriceValido)
    };

        _repository
            .FindAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new PagedList<Produto>(produtos, 2, 10, 25));

        var result = await _service.FindAllAsync(2, 10, _cancellationToken);

        var item = Assert.Single(result.Items);
        Assert.Equal(NameValido, item.Name);
        Assert.Equal(TypeValido, item.Type);
        Assert.Equal(UnitPriceValido, item.UnitPrice);

        Assert.Equal(2, result.CurrentPage);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(3, result.TotalPages);

        await _repository.Received(1).FindAllAsync(2, 10, _cancellationToken);
    }

    [Fact]
    public async Task FindAllAsync_SemResultados_DeveRetornarListaVazia()
    {
        _repository
            .FindAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new PagedList<Produto>(new List<Produto>(), 1, 10, 0));
        var result = await _service.FindAllAsync(1, 10, _cancellationToken);
        Assert.Empty(result.Items);
        Assert.Equal(1, result.CurrentPage);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        await _repository.Received(1).FindAllAsync(1, 10, _cancellationToken);
    }

    [Fact]
    public async Task FindOneAsync_ComProdutoExistente_DeveRetornarDto()
    {
        var produto = new Produto(NameValido, TypeValido, UnitPriceValido);

        var id = Guid.NewGuid();

        _repository
            .FindOneAsync(id, Arg.Any<CancellationToken>())
            .Returns(produto);

        var result = await _service.FindOneAsync(id, _cancellationToken);

        Assert.NotNull(result);
        Assert.Equal(NameValido, result.Name);
        Assert.Equal(TypeValido, result.Type);
        Assert.Equal(UnitPriceValido, result.UnitPrice);

        await _repository.Received(1).FindOneAsync(id, _cancellationToken);
    }

    [Fact]
    public async Task FindOneAsync_ComIdInexistente_DeveRetornarNull()
    {
        var id = Guid.NewGuid();

        _repository
            .FindOneAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Produto?)null);

        var result = await _service.FindOneAsync(id, _cancellationToken);

        Assert.Null(result);
        await _repository.Received(1).FindOneAsync(id, _cancellationToken);
    }

    [Fact]
    public async Task UpdateAsync_ComIdExistente_DeveAtualizarEMapearParaDto()
    {
        var id = Guid.NewGuid();

        var produtoAtualizado = new Produto(NameValido, TypeValido, UnitPriceValido);

        _repository
            .UpdateAsync(id, Arg.Any<Produto>(), Arg.Any<CancellationToken>())
            .Returns(produtoAtualizado);

        var dto = new ProdutoPatchDTO
        {
            Name = NameValido,
            Type = TypeValido,
            UnitPrice = UnitPriceValido
        };

        var result = await _service.UpdateAsync(id, dto, _cancellationToken);

        Assert.NotNull(result);
        Assert.Equal(NameValido, result.Name);
        Assert.Equal(TypeValido, result.Type);
        Assert.Equal(UnitPriceValido, result.UnitPrice);
        await _repository.Received(1).UpdateAsync(id, Arg.Any<Produto>(), _cancellationToken);
    }

    [Fact]
    public async Task UpdateAsync_ComIdInexistente_DeveRetornarNull()
    {
        var id = Guid.NewGuid();

        _repository
            .UpdateAsync(id, Arg.Any<Produto>(), Arg.Any<CancellationToken>())
            .Returns((Produto?)null);

        var dto = new ProdutoPatchDTO
        {
            Name = NameValido,
            Type = TypeValido,
            UnitPrice = UnitPriceValido
        };

        var result = await _service.UpdateAsync(id, dto, _cancellationToken);

        Assert.Null(result);
        await _repository.Received(1).UpdateAsync(id, Arg.Any<Produto>(), _cancellationToken);
    }

    [Fact]
    public async Task DeleteAsync_SemIdInexistente_DeveRetornarFalse()
    {
        var id = Guid.NewGuid();

        _repository
            .DeleteAsync(id, Arg.Any<CancellationToken>())
            .Returns(false);

        var result = await _service.DeleteAsync(id, _cancellationToken);

        Assert.False(result);
        await _repository.Received(1).DeleteAsync(id, _cancellationToken);
    }
    
    [Fact]
    public async Task DeleteAsync_ComIdExistente_DeveRetornarTrue()
    {
        var id = Guid.NewGuid();

        _repository
            .DeleteAsync(id, Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await _service.DeleteAsync(id, _cancellationToken);

        Assert.True(result);
        await _repository.Received(1).DeleteAsync(id, _cancellationToken);
    }
}
