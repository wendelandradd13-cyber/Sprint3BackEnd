namespace SistemaLanchonete.Models
{
    public class ItemCardapio
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Categoria { get; set; } = "Lanche";
        public decimal Preco { get; set; }
        public bool Disponivel { get; set; } = true;
        public int QuantidadeEstoque { get; set; } = 0;
    }
}