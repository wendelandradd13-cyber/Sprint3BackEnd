using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaLanchonete.Data;
using SistemaLanchonete.DTOs;
using SistemaLanchonete.Models;
using SistemaLanchonete.Services;

namespace SistemaLanchonete.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UsuarioRegistroDTO dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { mensagem = "Este e-mail já está cadastrado." });

            var novoUsuario = new Usuario
            {
                NomeUsuario = dto.Nome,
                Email = dto.Email,
                Senha = dto.Senha,
                Perfil = "Cliente"
            };

            await _context.Usuarios.AddAsync(novoUsuario);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Usuário registrado com sucesso!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u =>
                u.Email == dto.Email && u.Senha == dto.Senha);

            if (usuario == null)
                return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

            var token = _tokenService.GerarToken(usuario);
            return Ok(new { token });
        }
    }
}