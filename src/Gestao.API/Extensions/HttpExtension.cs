using Gestao.API.Models;
using System.Text.Json;

namespace Gestao.API.Extensions;

public static class HttpExtension
{
    public static void AddPaginationHeader(this HttpResponse response, PaginationHeader paginationHeader)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        response.Headers.Add("Pagination", JsonSerializer.Serialize(paginationHeader, jsonOptions));
        response.Headers.Add("Access-Control-Expose-Headers", "Pagination");
    }
}
