using Gestao.Domain.Entities;
using Gestao.Domain.Interfaces;
using Gestao.Domain.Pagination;
using Gestao.Infra.Data.Context;
using Gestao.Infra.Data.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Gestao.Infra.Data.Repositories;

public sealed class ProdutoRepository : IProdutoRepository
{
    private readonly ApplicationDbContext _context;
    public ProdutoRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Produto> CreateAsync(Produto produto, CancellationToken cancellationToken = default)
    {
       _context.Produto.Add(produto);

        await _context.SaveChangesAsync(cancellationToken);

        return produto;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var produto = await _context.Produto
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (produto is null) return false;

        _context.Produto.Remove(produto);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<PagedList<Produto>> FindAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.Produto
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ThenBy(p=> p.Id);

        return await PaginationHelper.CreatePagedListAsync(query, pageNumber, pageSize, cancellationToken);

    }

    public async Task<Produto?> FindOneAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Produto
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Produto?> UpdateAsync(Guid id, Produto produtoUpdate, CancellationToken cancellationToken = default)
    {
        var produto = await _context.Produto
            .FirstOrDefaultAsync(p=> p.Id == id, cancellationToken);

        if ( produto is null) return null;

        produto.Update(produtoUpdate.Name, produtoUpdate.Type, produtoUpdate.UnitPrice);
        await _context.SaveChangesAsync(cancellationToken);

        return produto;
    }
}
