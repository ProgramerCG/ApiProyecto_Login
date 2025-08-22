using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Api.Data;

namespace Proyecto_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MaterialesController : ControllerBase
    {
        private readonly InventarioDbContext _context;

        public MaterialesController(InventarioDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetTodos()
        {
            var materiales = await _context.MaterialDef.ToListAsync();
            return Ok(materiales);
        }

        [HttpGet("mis-materiales")]
        [Authorize(Roles = "Inventariador")]
        public async Task<IActionResult> GetPorLocal()
        {
            var local = User.FindFirst("LocalAsignado")?.Value;
            var materiales = await _context.MaterialDef
                .Where(m => m.Local == local)
                .ToListAsync();

            return Ok(materiales);
        }
    }
}
