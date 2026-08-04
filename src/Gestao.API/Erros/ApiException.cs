namespace Gestao.API.Erros
{
    /// <summary>
    /// Formato padrão de resposta de erro da API.
    /// </summary>
    public class ApiException
    {
        public ApiException(string statusCode, string message, string? details)
        {
            StatusCode = statusCode;
            Message = message;
            Details = details;
        }

        /// <summary>
        /// Código HTTP do erro. Exemplo: "404".
        /// </summary>
        public string StatusCode { get; set; }

        /// <summary>
        /// Descrição do erro. Em erros 5xx traz uma mensagem genérica,
        /// para não expor detalhes internos da aplicação.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Detalhamento técnico da exceção, preenchido apenas no ambiente
        /// de desenvolvimento. Em produção é sempre nulo.
        /// </summary>
        public string? Details { get; set; }
    }
}
