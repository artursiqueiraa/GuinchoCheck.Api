using GuinchoCheck.Api.Data;
using GuinchoCheck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuinchoCheck.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PerfisController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PerfisController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var perfis = await _context.PerfisAcesso.ToListAsync();
            return Ok(perfis);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PerfilRequest request)
        {
            var perfil = new PerfilAcesso
            {
                Nome = request.Nome,
                Permissoes = request.Permissoes ?? new List<string>()
            };

            _context.PerfisAcesso.Add(perfil);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = perfil.Id }, perfil);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(uint id, [FromBody] PerfilRequest request)
        {
            var perfil = await _context.PerfisAcesso.FindAsync(id);
            if (perfil == null) return NotFound();

            if (!string.IsNullOrEmpty(request.Nome)) perfil.Nome = request.Nome;
            if (request.Permissoes != null) perfil.Permissoes = request.Permissoes;

            await _context.SaveChangesAsync();
            return Ok(perfil);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(uint id)
        {
            if (id == 1 || id == 2) return BadRequest(new { Message = "Perfis padrão não podem ser excluídos." });

            var perfil = await _context.PerfisAcesso.FindAsync(id);
            if (perfil == null) return NotFound();

            if (await _context.Usuarios.AnyAsync(u => u.PerfilId == id))
                return BadRequest(new { Message = "Existem usuários vinculados a este perfil." });

            _context.PerfisAcesso.Remove(perfil);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

    public class PerfilRequest
    {
        public string Nome { get; set; } = string.Empty;
        public List<string>? Permissoes { get; set; }
    }
}
