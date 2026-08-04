using Gestao.Domain.Entities;
using Gestao.Domain.Pagination;

namespace Gestao.Domain.Interfaces;

public interface IProdutoRepository
{
    Task<Produto> CreateAsync(Produto produto, CancellationToken cancellationToken = default);
    Task<PagedList<Produto>> FindAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Produto?> FindOneAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Produto?> UpdateAsync(Guid id, Produto produtoUpdate, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

}
