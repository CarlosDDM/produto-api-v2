using System.Text.Json.Serialization;

namespace Gestao.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ProdutoType>))]
public enum ProdutoType
{
    Material = 1,

    [JsonStringEnumMemberName("Serviço")]
    Servico = 2,

}
