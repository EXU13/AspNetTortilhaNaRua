using System.ComponentModel.DataAnnotations;

namespace TortilhaNaRua.Core.Models
{
    public class Produto
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        public string Descricao { get; set; }

        [DataType(DataType.Currency)]
        public decimal Preco { get; set; }

        // Caminho da imagem no wwwroot
        public string ImagemUrl { get; set; }
    
}