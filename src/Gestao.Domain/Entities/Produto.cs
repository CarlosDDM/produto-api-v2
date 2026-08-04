using Gestao.Domain.Enums;

namespace Gestao.Domain.Entities;

public sealed class Produto
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public ProdutoType Type { get; private set; }
    public decimal UnitPrice { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Produto() { }

    public Produto(string name, ProdutoType type, decimal unitPrice)
    { 
        Name = name;
        Type = type;
        UnitPrice = unitPrice;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string? name, ProdutoType? type, decimal? unitPrice)
    {
        Name = name ?? Name;
        Type = type is null or 0 ? Type : type.Value;
        UnitPrice = unitPrice is null or 0 ? UnitPrice : unitPrice.Value;
        UpdatedAt = DateTime.UtcNow;
    }
}
