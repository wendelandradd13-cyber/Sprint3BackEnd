using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaLanchonete.Data;
using SistemaLanchonete.Models;

namespace SistemaLanchonete.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CardapioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CardapioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            var itens = await _context.ItensCardapio.ToListAsync();
            return Ok(itens);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Criar([FromBody] ItemCardapio item)
        {
            await _context.ItensCardapio.AddAsync(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ItemCardapio itemAtualizado)
        {
            var item = await _context.ItensCardapio.FindAsync(id);
            if (item == null)
                return NotFound(new { mensagem = "Item não encontrado." });

            item.Nome = itemAtualizado.Nome;
            item.Descricao = itemAtualizado.Descricao;
            item.Categoria = itemAtualizado.Categoria;
            item.Preco = itemAtualizado.Preco;
            item.Disponivel = itemAtualizado.Disponivel;
            item.QuantidadeEstoque = itemAtualizado.QuantidadeEstoque;

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Excluir(int id)
        {
            var item = await _context.ItensCardapio.FindAsync(id);
            if (item == null)
                return NotFound(new { mensagem = "Item não encontrado." });

            _context.ItensCardapio.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Item removido do cardápio." });
        }
    }
}