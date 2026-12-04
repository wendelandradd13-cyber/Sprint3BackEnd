using SistemaLanchonete.DTOs;
using SistemaLanchonete.Models;
using SistemaLanchonete.Repositories;

namespace SistemaLanchonete.Services
{
    public class PedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly ICardapioRepository _cardapioRepository;

        public PedidoService(IPedidoRepository pedidoRepository, ICardapioRepository cardapioRepository)
        {
            _pedidoRepository = pedidoRepository;
            _cardapioRepository = cardapioRepository;
        }

        public async Task<Pedido> CriarPedidoAsync(int usuarioId, CriarPedidoDTO dto)
        {
            if (dto.Itens == null || !dto.Itens.Any())
                throw new Exception("O carrinho está vazio.");

            var pedido = new Pedido
            {
                UsuarioId = usuarioId,
                DataPedido = DateTime.Now,
                Status = "Realizado"
            };

            decimal valorTotal = 0;

            foreach (var itemDto in dto.Itens)
            {
                if (itemDto.Quantidade <= 0)
                    throw new Exception("A quantidade de cada item deve ser maior que zero.");

                var produto = await _cardapioRepository.ObterPorIdAsync(itemDto.ItemCardapioId);
                if (produto == null)
                    throw new Exception($"Item do cardápio ID {itemDto.ItemCardapioId} não encontrado.");

                if (!produto.Disponivel || produto.QuantidadeEstoque < itemDto.Quantidade)
                    throw new Exception($"Estoque insuficiente para '{produto.Nome}'. Disponível: {produto.QuantidadeEstoque} un.");

                // Desconta do estoque e marca como indisponível se zerar
                produto.QuantidadeEstoque -= itemDto.Quantidade;
                if (produto.QuantidadeEstoque == 0)
                    produto.Disponivel = false;

                await _cardapioRepository.AtualizarAsync(produto);

                var subtotal = produto.Preco * itemDto.Quantidade;
                valorTotal += subtotal;

                pedido.Itens.Add(new ItemPedido
                {
                    ItemCardapioId = produto.Id,
                    Quantidade = itemDto.Quantidade,
                    PrecoUnitario = produto.Preco
                });
            }

            pedido.ValorTotal = valorTotal;
            await _pedidoRepository.AdicionarAsync(pedido);

            return pedido;
        }

        public async Task<List<Pedido>> ObterHistoricoAsync(int usuarioId, bool isAdmin)
        {
            return await _pedidoRepository.ObterHistoricoAsync(usuarioId, isAdmin);
        }
    }
}