using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ProyectoFinal_Pro_Cat_Usu.Models;
using ProyectoFinal_Pro_Cat_Usu.Service.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProyectoFinal_Pro_Cat_Usu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IConfiguration _configuration;

        public UsuarioController(IUsuarioService usuarioService, IConfiguration configuration)
        {
            _usuarioService = usuarioService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> login(Usuario usuario)
        {
            if (usuario == null)
            {
                return BadRequest(new { Message = "Datos de usuario son requeridos" });
            }

            if (string.IsNullOrWhiteSpace(usuario.Username))
            {
                return BadRequest(new { Message = "El Username es requerido" });
            }

            if (string.IsNullOrWhiteSpace(usuario.Password))
            {
                return BadRequest(new { Message = "El Password es requerido" });
            }

            Usuario temporal = _usuarioService.Login(usuario.Username, usuario.Password);

            if (temporal.UsuarioId == 0)
            {
                return BadRequest(new { Message = "Credenciales Incorrectas" });
            }

            // Generar Token JWT
            string token = GenerarToken(temporal);

            return Ok(new { Message = "Login Exitoso", Token = token });
        }

        private string GenerarToken(Usuario usuario)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
                new Claim(ClaimTypes.Name, usuario.Username)
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
