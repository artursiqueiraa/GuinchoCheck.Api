using GuinchoCheck.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuinchoCheck.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuditoriaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuditoriaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await _context.LogsAuditoria
                .OrderByDescending(x => x.DataHora)
                .Take(100)
                .ToListAsync();

            var usuarios = await _context.Usuarios.ToDictionaryAsync(u => u.Id, u => u.Nome);

            var result = logs.Select(l => new
            {
                l.Id,
                l.TabelaAlterada,
                l.RegistroId,
                l.Acao,
                UsuarioNome = l.UsuarioId.HasValue && usuarios.ContainsKey(l.UsuarioId.Value) ? usuarios[l.UsuarioId.Value] : "Sistema",
                l.ValoresAntigos,
                l.ValoresNovos,
                l.DataHora
            });

            return Ok(result);
        }

        [HttpGet("erros")]
        public async Task<IActionResult> GetErros()
        {
            var erros = await _context.LogsErros
                .OrderByDescending(x => x.DataHora)
                .Take(50)
                .ToListAsync();

            return Ok(erros);
        }
    }
}
