using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaLanchonete.DTOs;
using SistemaLanchonete.Services;
using System.Security.Claims;

namespace SistemaLanchonete.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PedidoController : ControllerBase
    {
        private readonly PedidoService _pedidoService;

        public PedidoController(PedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<IActionResult> FinalizarPedido([FromBody] CriarPedidoDTO dto)
        {
            try
            {
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(usuarioIdClaim))
                    return Unauthorized();

                int usuarioId = int.Parse(usuarioIdClaim);
                var pedido = await _pedidoService.CriarPedidoAsync(usuarioId, dto);

                return Ok(new
                {
                    mensagem = $"Pedido #{pedido.Id} realizado com sucesso! Total: R$ {pedido.ValorTotal:F2}",
                    pedido
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet("historico")]
        public async Task<IActionResult> ObterHistorico()
        {
            var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(usuarioIdClaim))
                return Unauthorized();

            int usuarioId = int.Parse(usuarioIdClaim);
            bool isAdmin = User.IsInRole("Admin");

            var pedidos = await _pedidoService.ObterHistoricoAsync(usuarioId, isAdmin);
            return Ok(pedidos);
        }
    }
}