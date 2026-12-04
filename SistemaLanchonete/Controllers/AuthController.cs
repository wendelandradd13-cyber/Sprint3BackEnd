using Microsoft.AspNetCore.Mvc;
using SistemaLanchonete.DTOs;
using SistemaLanchonete.Models;
using SistemaLanchonete.Repositories;
using SistemaLanchonete.Services;

namespace SistemaLanchonete.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly TokenService _tokenService;

        public AuthController(IUsuarioRepository usuarioRepository, TokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _tokenService = tokenService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UsuarioRegistroDTO dto)
        {
            var usuarioExistente = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
            if (usuarioExistente != null)
                return BadRequest(new { mensagem = "Este e-mail já está cadastrado." });

            var novoUsuario = new Usuario
            {
                NomeUsuario = dto.Nome,
                Email = dto.Email,
                Senha = dto.Senha,
                Perfil = "Cliente"
            };

            await _usuarioRepository.AdicionarAsync(novoUsuario);

            return Ok(new { mensagem = "Usuário registrado com sucesso!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email);

            if (usuario == null || usuario.Senha != dto.Senha)
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

            var token = _tokenService.GerarToken(usuario);
            return Ok(new { token });
        }
    }
}