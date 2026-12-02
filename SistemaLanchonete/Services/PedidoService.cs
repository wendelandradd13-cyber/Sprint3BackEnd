using Microsoft.EntityFrameworkCore;
using SistemaLanchonete.Data;
using SistemaLanchonete.DTOs;
using SistemaLanchonete.Models;

namespace SistemaLanchonete.Services
{
    public class PedidoService
    {
        private readonly AppDbContext _context;

        public PedidoService(AppDbContext context)
        {
            _context = context;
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

                var produto = await _context.ItensCardapio.FindAsync(itemDto.ItemCardapioId);
                if (produto == null)
                    throw new Exception($"Item do cardápio ID {itemDto.ItemCardapioId} não encontrado.");

                if (!produto.Disponivel || produto.QuantidadeEstoque < itemDto.Quantidade)
                    throw new Exception($"Estoque insuficiente para '{produto.Nome}'. Disponível: {produto.QuantidadeEstoque} un.");

                // Desconta do estoque e marca como indisponível se zerar
                produto.QuantidadeEstoque -= itemDto.Quantidade;
                if (produto.QuantidadeEstoque == 0)
                    produto.Disponivel = false;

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

            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();

            return pedido;
        }

        public async Task<List<Pedido>> ObterHistoricoAsync(int usuarioId, bool isAdmin)
        {
            var query = _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.ItemCardapio)
                .OrderByDescending(p => p.DataPedido)
                .AsQueryable();

            if (!isAdmin)
                query = query.Where(p => p.UsuarioId == usuarioId);

            return await query.ToListAsync();
        }
    }
}