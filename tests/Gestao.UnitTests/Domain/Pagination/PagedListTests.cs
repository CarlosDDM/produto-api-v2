using Gestao.Domain.Pagination;

namespace Gestao.UnitTests.Domain.Pagination;

public class PagedListTests
{
    [Fact]
    public void Construtor_DevePreencherAsPropriedades()
    {
        var items = new List<string> { "a", "b" };

        var paged = new PagedList<string>(items, 2, 10, 25);

        Assert.Equal(items, paged.Items);
        Assert.Equal(2, paged.CurrentPage);
        Assert.Equal(10, paged.PageSize);
        Assert.Equal(25, paged.TotalCount);
    }

    [Theory]
    [InlineData(25, 10, 3)]
    [InlineData(20, 10, 2)]
    [InlineData(5, 10, 1)]
    [InlineData(0, 10, 0)]
    public void Construtor_DeveCalcularTotalPagesArredondandoParaCima(int totalCount, int pageSize, int totalPagesEsperado)
    {
        var paged = new PagedList<string>([], 1, pageSize, totalCount);

        Assert.Equal(totalPagesEsperado, paged.TotalPages);
    }

    [Fact]
    public void Construtor_DeveMaterializarOsItens()
    {
        var origem = new List<string> { "a" };

        var paged = new PagedList<string>(origem, 1, 10, 1);
        origem.Add("b");

        Assert.Single(paged.Items);
    }

    [Fact]
    public void Construtor_SemItens_DeveRetornarListaVazia()
    {
        var paged = new PagedList<string>([], 1, 10, 0);

        Assert.Empty(paged.Items);
    }
}
