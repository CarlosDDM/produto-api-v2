using Gestao.API.Erros;
using Gestao.API.Extensions;
using Gestao.API.Models;
using Gestao.Application.DTOs.Produto;
using Gestao.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gestao.API.Controllers;

/// <summary>
/// Gerencia o cadastro de produtos.
/// </summary>
/// <remarks>
/// Todos os endpoints exigem autenticação Basic. Erros são devolvidos no
/// formato <see cref="ApiException"/>, exceto os de validação, que seguem
/// o padrão <see cref="ValidationProblemDetails"/> do ASP.NET.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ApiException>(StatusCodes.Status500InternalServerError)]
public class ProdutoController : Controller
{
    private readonly IProdutoService _service;
    public ProdutoController(IProdutoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Lista todos os produtos cadastrados.
    /// </summary>
    /// <param name="paginationParams">Número e tamanho da página desejada.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <returns>Todos os produtos, ou uma lista vazia se não houver nenhum.</returns>
    /// <response code="200">Produtos retornados com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Produces("application/json")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams paginationParams, CancellationToken cancellationToken)
    {
        var produtos = await _service.FindAllAsync(paginationParams.PageNumber, paginationParams.PageSize,cancellationToken);
        Response.AddPaginationHeader
            (
                new PaginationHeader(
                    paginationParams.PageNumber, paginationParams.PageSize, produtos.TotalCount, produtos.TotalPages
                )
            );
        return Ok(produtos);
    }

    /// <summary>
    /// Busca um produto pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador do produto.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <returns>O produto correspondente ao identificador informado.</returns>
    /// <response code="200">Produto encontrado.</response>
    /// <response code="404">Não existe produto com o identificador informado.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiException>(StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var produto = await _service.FindOneAsync(id, cancellationToken);
        if (produto == null)
            throw new NotFoundException($"Produto com o id {id} não foi encontrado.");

        return Ok(produto);
    }

    /// <summary>
    /// Cadastra um novo produto.
    /// </summary>
    /// <param name="produto">Dados do produto a ser cadastrado.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <returns>O produto cadastrado, já com o identificador gerado.</returns>
    /// <response code="201">Produto cadastrado. O cabeçalho Location aponta para o novo recurso.</response>
    /// <response code="400">Dados inválidos. O corpo detalha os campos recusados.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [Consumes("application/json")]
    [Produces("application/json")]
    public async Task<IActionResult> Post([FromBody] ProdutoCreateDTO produto, CancellationToken cancellationToken)
    {
       var result = await _service.CreateAsync(produto, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    /// <summary>
    /// Atualiza parcialmente um produto.
    /// </summary>
    /// <remarks>
    /// Somente os campos informados são alterados; os omitidos permanecem
    /// com o valor atual.
    /// </remarks>
    /// <param name="id">Identificador do produto.</param>
    /// <param name="produto">Campos a serem alterados.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <returns>O produto com os dados já atualizados.</returns>
    /// <response code="200">Produto atualizado.</response>
    /// <response code="400">Dados inválidos. O corpo detalha os campos recusados.</response>
    /// <response code="404">Não existe produto com o identificador informado.</response>
    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiException>(StatusCodes.Status404NotFound)]
    [Consumes("application/json")]
    [Produces("application/json")]
    public async Task<IActionResult> Patch(Guid id, [FromBody] ProdutoPatchDTO produto, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(id, produto, cancellationToken);
        if (result is null)
            throw new NotFoundException($"Produto com o id {id} não foi encontrado.");

        return Ok(result);
    }

    /// <summary>
    /// Remove um produto.
    /// </summary>
    /// <param name="id">Identificador do produto.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <response code="204">Produto removido.</response>
    /// <response code="404">Não existe produto com o identificador informado.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ApiException>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);
        if (!result)
            throw new NotFoundException($"Produto com o id {id} não foi encontrado.");

        return NoContent();
    }
}
