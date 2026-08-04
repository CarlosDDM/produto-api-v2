using Gestao.Domain.Enums;

namespace Gestao.Application.DTOs.Produto;

public class ProdutoGetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public ProdutoType Type { get; set; }
    public decimal UnitPrice { get; set; }

}
