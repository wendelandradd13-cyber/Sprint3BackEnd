namespace SistemaLanchonete.DTOs
{
    public class ItemPedidoRequestDTO
    {
        public int ItemCardapioId { get; set; }
        public int Quantidade { get; set; }
    }

    public class CriarPedidoDTO
    {
        public List<ItemPedidoRequestDTO> Itens { get; set; } = new();
    }
}