using Microsoft.EntityFrameworkCore;
using SistemaLanchonete.Data;
using SistemaLanchonete.Models;

namespace SistemaLanchonete.Repositories
{
    public interface IPedidoRepository
    {
        Task AdicionarAsync(Pedido pedido);
        Task<List<Pedido>> ObterHistoricoAsync(int usuarioId, bool isAdmin);
    }

    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Pedido pedido)
        {
            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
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