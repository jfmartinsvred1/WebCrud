using System.ComponentModel.DataAnnotations;

namespace WebCrud.Models
{
    public class Produto
    {
        [Key]
        public Guid ProdutoId { get; set; } = Guid.NewGuid();
        [MaxLength(100)]
        [MinLength(3)]
        public string Name { get; set; }
        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "O preço deve ser maior ou igual a 0.")]
        public decimal Price { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "O estoque deve ser maior ou igual a 0.")]
        public int Stock { get; set; }
        public string Category { get; set; }
    }
}
