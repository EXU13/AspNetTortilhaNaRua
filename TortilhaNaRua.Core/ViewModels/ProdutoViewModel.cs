using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TortilhaNaRua.Core.ViewModels
{
    public class ProdutoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }

        public string Descricao { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório.")]
        [DataType(DataType.Currency)]
        public decimal Preco { get; set; }

        public IFormFile ImagemUpload { get; set; }

        public string ImagemUrlAtual { get; set; }
    }
}
