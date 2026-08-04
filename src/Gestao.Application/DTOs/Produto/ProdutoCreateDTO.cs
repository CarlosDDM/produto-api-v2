using Gestao.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gestao.Application.DTOs.Produto;

public class ProdutoCreateDTO
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "O nome deve ter entre {2} e {1} caracteres.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "O tipo do produto é obrigatório.")]
    [EnumDataType(typeof(ProdutoType),
        ErrorMessage = "Tipo inválido. Valores aceitos: Material, Serviço.")]
    public ProdutoType Type { get; set; }

    [Required(ErrorMessage = "O preço unitário do produto é obrigatório.")]
    [Range(typeof(decimal), "0.01", "9999999.99",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "O valor unitário deve estar entre {1} e {2}.")]
    public decimal UnitPrice { get; set; }

}
