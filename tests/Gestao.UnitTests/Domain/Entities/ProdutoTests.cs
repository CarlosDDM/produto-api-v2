using Gestao.Domain.Entities;
using Gestao.Domain.Enums;

namespace Gestao.UnitTests.Domain.Entities;

public class ProdutoTests
{
    private const string NameValido = "Produto Teste";
    private const decimal UnitPriceValido = 10.0m;
    private const ProdutoType TypeValido = ProdutoType.Material;

    private static Produto CriarProdutoValido()
        => new(NameValido, TypeValido, UnitPriceValido);

    [Fact]
    public void Construtor_ComValoresValidos_DevePreencherPropriedades()
    {
        var antes = DateTime.UtcNow;

        var produto = new Produto(NameValido, TypeValido, UnitPriceValido);

        Assert.Equal(NameValido, produto.Name);
        Assert.Equal(TypeValido, produto.Type);
        Assert.Equal(UnitPriceValido, produto.UnitPrice);
        Assert.InRange(produto.CreatedAt, antes, DateTime.UtcNow);
        Assert.Null(produto.UpdatedAt);
        Assert.Equal(Guid.Empty, produto.Id);
    }

    [Fact]
    public void Update_ComTodosOsValores_DeveAtualizarPropriedadesEUpdatedAt()
    {
        var produto = CriarProdutoValido();
        var antes = DateTime.UtcNow;

        produto.Update("Nome Novo", ProdutoType.Servico, 99.90m);

        Assert.Equal("Nome Novo", produto.Name);
        Assert.Equal(ProdutoType.Servico, produto.Type);
        Assert.Equal(99.90m, produto.UnitPrice);
        Assert.NotNull(produto.UpdatedAt);
        Assert.InRange(produto.UpdatedAt.Value, antes, DateTime.UtcNow);
    }

    [Fact]
    public void Update_ComTudoNulo_DeveManterOsValoresAtuais()
    {
        var produto = CriarProdutoValido();

        produto.Update(null, null, null);

        Assert.Equal(NameValido, produto.Name);
        Assert.Equal(TypeValido, produto.Type);
        Assert.Equal(UnitPriceValido, produto.UnitPrice);
    }

    [Fact]
    public void Update_ComZeros_DeveManterOsValoresAtuais()
    {
        var produto = CriarProdutoValido();

        produto.Update(null, (ProdutoType)0, 0m);

        Assert.Equal(TypeValido, produto.Type);
        Assert.Equal(UnitPriceValido, produto.UnitPrice);
    }
}
