using Gestao.API.Controllers;
using Gestao.API.Erros;
using Gestao.API.Models;
using Gestao.Application.DTOs.Produto;
using Gestao.Application.Interfaces;
using Gestao.Domain.Enums;
using Gestao.Domain.Pagination;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace Gestao.UnitTests.API;

public class ProdutoControllerTests
{
    private readonly IProdutoService _service;
    private readonly ProdutoController _controller;
    private readonly CancellationToken _cancellationToken;

    public ProdutoControllerTests()
    {
        _service = Substitute.For<IProdutoService>();
        _controller = new ProdutoController(_service);
        _cancellationToken = new CancellationTokenSource().Token;
    }

    [Fact]
    public async Task Post_ComDtoValido_DeveRepassarParaOServiceERetornarCreated()
    {
        var produtoCreateDto = new ProdutoCreateDTO
        {
            Name = "Produto Teste",
            Type = ProdutoType.Material,
            UnitPrice = 10.0m
        };

        var criado = new ProdutoGetDTO
        {
            Id = Guid.NewGuid(),
            Name = produtoCreateDto.Name,
            Type = produtoCreateDto.Type,
            UnitPrice = produtoCreateDto.UnitPrice
        };

        _service
            .CreateAsync(Arg.Any<ProdutoCreateDTO>(), Arg.Any<CancellationToken>())
            .Returns(criado);

        var result = await _controller.Post(produtoCreateDto, _cancellationToken);

        await _service.Received(1).CreateAsync(produtoCreateDto, _cancellationToken);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(ProdutoController.Get), created.ActionName);
        Assert.Equal(criado.Id, created.RouteValues!["id"]);
        Assert.Same(criado, created.Value);
    }

    [Fact]
    public async Task Get_DeveRetornarUmaListaDeProdutos()
    {
        var produtos = new List<ProdutoGetDTO>
        {
            new ProdutoGetDTO { Id = Guid.NewGuid(), Name = "Produto 1", Type = ProdutoType.Material, UnitPrice = 10.0m },
            new ProdutoGetDTO { Id = Guid.NewGuid(), Name = "Produto 2", Type = ProdutoType.Servico, UnitPrice = 20.0m }
        };
        _service
            .FindAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(new PagedList<ProdutoGetDTO>(produtos, 1, 10, produtos.Count));

        var result = await _controller.GetAll(new PaginationParams { PageNumber = 1, PageSize = 10 }, _cancellationToken);

        await _service.Received(1).FindAllAsync(1, 10, _cancellationToken);
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProdutos = Assert.IsAssignableFrom<PagedList<ProdutoGetDTO>>(okResult.Value);
        Assert.Equal(produtos, returnedProdutos.Items);
        Assert.Equal(produtos.Count, returnedProdutos.TotalCount);
    }

    [Fact]
    public async Task Get_ComIdValido_DeveRetornarProduto()
    {
        var produtoId = Guid.NewGuid();
        var produto = new ProdutoGetDTO { Id = produtoId, Name = "Produto Teste", Type = ProdutoType.Material, UnitPrice = 10.0m };
        _service
            .FindOneAsync(produtoId, Arg.Any<CancellationToken>())
            .Returns(produto);

        var result = await _controller.Get(produtoId, _cancellationToken);

        await _service.Received(1).FindOneAsync(produtoId, _cancellationToken);
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(produto, okResult.Value);
    }

    [Fact]
    public async Task Get_ComIdInvalido_DeveRetornarNotFound()
    {
        var produtoId = Guid.NewGuid();
        _service
            .FindOneAsync(produtoId, Arg.Any<CancellationToken>())
            .Returns((ProdutoGetDTO?)null);

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _controller.Get(produtoId, _cancellationToken));
        await _service.Received(1).FindOneAsync(produtoId, _cancellationToken);
        Assert.Equal($"Produto com o id {produtoId} não foi encontrado.", exception.Message);
    }

    [Fact]
    public async Task Delete_ComIdValido_DeveChamarServiceERetornarNoContent()
    {
        var produtoId = Guid.NewGuid();
        _service
            .DeleteAsync(produtoId, Arg.Any<CancellationToken>())
            .Returns(true);

        var result = await _controller.Delete(produtoId, _cancellationToken);

        await _service.Received(1).DeleteAsync(produtoId, _cancellationToken);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ComIdInvalido_DeveChamarServiceERetornarNotFound()
    {
        var produtoId = Guid.NewGuid();
        _service
            .DeleteAsync(produtoId, Arg.Any<CancellationToken>())
            .Returns(false);

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _controller.Delete(produtoId, _cancellationToken));
        await _service.Received(1).DeleteAsync(produtoId, _cancellationToken);
        Assert.Equal($"Produto com o id {produtoId} não foi encontrado.", exception.Message);
    }

    [Fact]
    public async Task Patch_ComIdInvalido_DeveChamarServiceERetornarNotFound()
    {
        var produtoId = Guid.NewGuid();
        var produtoPatchDto = new ProdutoPatchDTO { Name = "Produto Atualizado" };
        _service
            .UpdateAsync(produtoId, produtoPatchDto, Arg.Any<CancellationToken>())
            .Returns((ProdutoGetDTO?)null);

        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _controller.Patch(produtoId, produtoPatchDto, _cancellationToken));
        await _service.Received(1).UpdateAsync(produtoId, produtoPatchDto, _cancellationToken);
        Assert.Equal($"Produto com o id {produtoId} não foi encontrado.", exception.Message);
    }

    [Fact]
    public async Task Patch_DeveChamarServiceERepassarProdutoAtualizado()
    {
        var produtoId = Guid.NewGuid();
        var produtoPatchDto = new ProdutoPatchDTO { Name = "Produto Atualizado" };
        var produtoAtualizado = new ProdutoGetDTO { Id = produtoId, Name = "Produto Atualizado", Type = ProdutoType.Material, UnitPrice = 10.0m };
        _service
            .UpdateAsync(produtoId, produtoPatchDto, Arg.Any<CancellationToken>())
            .Returns(produtoAtualizado);

        var result = await _controller.Patch(produtoId, produtoPatchDto, _cancellationToken);

        await _service.Received(1).UpdateAsync(produtoId, produtoPatchDto, _cancellationToken);
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(produtoAtualizado, okResult.Value);
    }
}
