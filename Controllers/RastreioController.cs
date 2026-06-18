using GuinchoCheck.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GuinchoCheck.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RastreioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RastreioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{hash}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTracking(string hash)
        {
            var atendimento = await _context.Atendimentos
                .Include(a => a.StatusLogs)
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.HashRastreio == hash);

            if (atendimento == null) return NotFound(new { Message = "Rastreamento não encontrado." });

            return Ok(new
            {
                atendimento.Id,
                atendimento.Status,
                MotoristaNome = atendimento.Usuario?.Nome,
                MotoristaFoto = atendimento.Usuario?.FotoPerfil,
                MotoristaTelefone = atendimento.Usuario?.Telefone,
                atendimento.Placa,
                atendimento.Marca,
                atendimento.Modelo,
                atendimento.LatAtual,
                atendimento.LngAtual,
                Historico = atendimento.StatusLogs.OrderByDescending(x => x.CriadoEm).Select(h => new
                {
                    h.StatusAnterior,
                    h.StatusNovo,
                    DataHora = h.CriadoEm,
                    h.Observacao
                })
            });
        }

        [HttpPost("me/gps")]
        [Authorize]
        public async Task<IActionResult> UpdateMyGps([FromBody] GpsRequest req)
        {
            var email = User.FindFirstValue(System.Security.Claims.ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var u = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email);
            if (u == null) return NotFound();

            // Buscar todos os atendimentos ATIVOS deste motorista (em coleta ou transito)
            await _context.Atendimentos
                .Where(a => a.UsuarioId == u.Id && (a.Status == Models.StatusAtendimento.em_coleta || a.Status == Models.StatusAtendimento.em_transporte))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(a => a.LatAtual, req.Lat)
                    .SetProperty(a => a.LngAtual, req.Lng));

            return Ok();
        }
    }

    public class GpsRequest
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}
