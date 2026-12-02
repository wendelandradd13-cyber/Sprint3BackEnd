using System.ComponentModel.DataAnnotations;

namespace SistemaLanchonete.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;

        public string Perfil { get; set; } = "Cliente"; // "Admin" ou "Cliente"
    }
}