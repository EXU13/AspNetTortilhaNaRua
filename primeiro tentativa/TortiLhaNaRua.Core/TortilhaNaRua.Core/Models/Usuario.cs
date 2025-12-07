using TortilhaNaRua.Core.Enums;

namespace TortilhaNaRua.Core.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; } // Armazenar o hash da senha
        public TipoUsuario TipoUsuario { get; set; }

        public ICollection<Pedido> Pedidos { get; set; }
    }
}