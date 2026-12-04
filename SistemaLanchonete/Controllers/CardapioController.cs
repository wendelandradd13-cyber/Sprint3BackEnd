using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaLanchonete.Models;
using SistemaLanchonete.Repositories;

namespace SistemaLanchonete.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CardapioController : ControllerBase
    {
        private readonly ICardapioRepository _cardapioRepository;

        public CardapioController(ICardapioRepository cardapioRepository)
        {
            _cardapioRepository = cardapioRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            var itens = await _cardapioRepository.ListarTodosAsync();
            return Ok(itens);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Criar([FromBody] ItemCardapio item)
        {
            await _cardapioRepository.AdicionarAsync(item);
            return Ok(item);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ItemCardapio itemAtualizado)
        {
            var item = await _cardapioRepository.ObterPorIdAsync(id);
            if (item == null)
                return NotFound(new { mensagem = "Item não encontrado." });

            item.Nome = itemAtualizado.Nome;
            item.Descricao = itemAtualizado.Descricao;
            item.Categoria = itemAtualizado.Categoria;
            item.Preco = itemAtualizado.Preco;
            item.Disponivel = itemAtualizado.Disponivel;
            item.QuantidadeEstoque = itemAtualizado.QuantidadeEstoque;

            await _cardapioRepository.AtualizarAsync(item);
            return Ok(item);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Excluir(int id)
        {
            var item = await _cardapioRepository.ObterPorIdAsync(id);
            if (item == null)
                return NotFound(new { mensagem = "Item não encontrado." });

            await _cardapioRepository.RemoverAsync(item);
            return Ok(new { mensagem = "Item removido do cardápio." });
        }
    }
}