using Gestao.Application.DTOs.Produto;
using Gestao.Domain.Pagination;

namespace Gestao.Application.Interfaces;

public interface IProdutoService
{
    Task<ProdutoGetDTO> CreateAsync(ProdutoCreateDTO dto, CancellationToken cancellationToken = default);
    Task<PagedList<ProdutoGetDTO>> FindAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ProdutoGetDTO?> FindOneAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProdutoGetDTO?> UpdateAsync(Guid id, ProdutoPatchDTO dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
