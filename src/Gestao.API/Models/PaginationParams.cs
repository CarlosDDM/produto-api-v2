using System.ComponentModel.DataAnnotations;

namespace Gestao.API.Models
{
    public class PaginationParams
    {
        [Range(1, int.MaxValue, ErrorMessage = "O número da pagina precisa ser maior que 1.")]
        public int PageNumber { get; set; } = 1;
        [Range(1, 50, ErrorMessage = "O tamanho da pagina precisa ser maior que 1 e menor que 50 items.")]
        public int PageSize { get; set; } = 20;
    }
}
