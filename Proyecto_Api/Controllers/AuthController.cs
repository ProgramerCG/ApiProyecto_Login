using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Api.Data;
using Proyecto_Api.Models;
using Proyecto_Api.Services;

namespace Proyecto_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly InventarioDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(InventarioDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.NombreUsuario == request.NombreUsuario
                                          && u.Contraseña == request.Contraseña);

            if (usuario == null)
                return Unauthorized("Usuario o contraseña incorrectos");

            var token = _jwtService.GenerarToken(usuario);

            return new LoginResponse
            {
                Token = token,
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol.Nombre,
                LocalAsignado = usuario.LocalAsignado
            };
        }
    }
}
