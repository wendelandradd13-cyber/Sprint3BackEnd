using Microsoft.EntityFrameworkCore;
using SistemaLanchonete.Data;
using SistemaLanchonete.Models;

namespace SistemaLanchonete.Repositories
{
    public interface ICardapioRepository
    {
        Task<List<ItemCardapio>> ListarTodosAsync();
        Task<ItemCardapio?> ObterPorIdAsync(int id);
        Task AdicionarAsync(ItemCardapio item);
        Task AtualizarAsync(ItemCardapio item);
        Task RemoverAsync(ItemCardapio item);
    }

    public class CardapioRepository : ICardapioRepository
    {
        private readonly AppDbContext _context;

        public CardapioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ItemCardapio>> ListarTodosAsync()
        {
            return await _context.ItensCardapio.ToListAsync();
        }

        public async Task<ItemCardapio?> ObterPorIdAsync(int id)
        {
            return await _context.ItensCardapio.FindAsync(id);
        }

        public async Task AdicionarAsync(ItemCardapio item)
        {
            await _context.ItensCardapio.AddAsync(item);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(ItemCardapio item)
        {
            _context.ItensCardapio.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(ItemCardapio item)
        {
            _context.ItensCardapio.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}