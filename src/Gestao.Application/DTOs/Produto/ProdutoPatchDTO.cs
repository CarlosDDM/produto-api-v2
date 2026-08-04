using Gestao.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gestao.Application.DTOs.Produto;

public class ProdutoPatchDTO
{
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "O nome deve ter entre {2} e {1} caracteres.")]
    public string? Name { get; set; }

    [EnumDataType(typeof(ProdutoType),
        ErrorMessage = "Tipo inválido. Valores aceitos: Material, Serviço.")]
    public ProdutoType? Type { get; set; }

    [Range(typeof(decimal), "0.01", "9999999.99",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "O valor unitário deve estar entre {1} e {2}.")]
    public decimal? UnitPrice { get; set; }
}
