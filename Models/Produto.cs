using System;

namespace ApiDotnet.Models
{
    public class Produto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Desc { get; set; }

        public decimal Preco { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
    