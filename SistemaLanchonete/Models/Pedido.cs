using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaLanchonete.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public DateTime DataPedido { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorTotal { get; set; }

        public string Status { get; set; } = "Realizado";

        public List<ItemPedido> Itens { get; set; } = new();
    }
}