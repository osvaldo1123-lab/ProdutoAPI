using System.ComponentModel.DataAnnotations;

namespace ApiDotnet.DTOs
{
    public class CreateProdutoDto
    {
        [Required(AllowEmptyStrings = false)]
        public string Nome { get; set; } = string.Empty;


        public string? Desc { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Preco { get; set; }
    }
}
