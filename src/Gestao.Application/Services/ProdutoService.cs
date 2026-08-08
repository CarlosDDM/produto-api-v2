using Gestao.Application.DTOs.Produto;
using Gestao.Application.Interfaces;
using Gestao.Domain.Entities;
using Gestao.Domain.Interfaces;
using Gestao.Domain.Pagination;
using MapsterMapper;

namespace Gestao.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly IMapper _mapper;

    public ProdutoService(IProdutoRepository produtoRepository, IMapper mapper)
    {
        _produtoRepository = produtoRepository;
        _mapper = mapper;
    }

    public async Task<ProdutoGetDTO> CreateAsync(ProdutoCreateDTO dto, CancellationToken cancellationToken = default)
    {
        var produto = _mapper.Map<Produto>(dto);

        var result = await _produtoRepository
            .CreateAsync(produto, cancellationToken);

        return _mapper.Map<ProdutoGetDTO>(result);   
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _produtoRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<PagedList<ProdutoGetDTO>> FindAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var result = await _produtoRepository.FindAllAsync(pageNumber, pageSize, cancellationToken); 
        var items = _mapper.Map<List<ProdutoGetDTO>>(result.Items);
        return new PagedList<ProdutoGetDTO>(items, pageNumber, pageSize, result.TotalCount);
    }

    public async Task<ProdutoGetDTO?> FindOneAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _produtoRepository.FindOneAsync(id, cancellationToken);

        return result is null ? null : _mapper.Map<ProdutoGetDTO>(result);
    }

    public async Task<ProdutoGetDTO?> UpdateAsync(Guid id, ProdutoPatchDTO dto, CancellationToken cancellationToken = default)
    {
        var produto = _mapper.Map<Produto>(dto);

        var result = await _produtoRepository.UpdateAsync(id, produto, cancellationToken);

        return result is null ? null : _mapper.Map<ProdutoGetDTO>(result);
    }
}
