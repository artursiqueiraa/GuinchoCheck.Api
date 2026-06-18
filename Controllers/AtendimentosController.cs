using GuinchoCheck.Api.Data;
using GuinchoCheck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GuinchoCheck.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AtendimentosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AtendimentosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            uint.TryParse(userIdStr, out var userId);

            IQueryable<Atendimento> query = _context.Atendimentos
                .Include(a => a.Usuario)
                .Include(a => a.ChecklistItens)
                .Include(a => a.Danos)
                .Include(a => a.Fotos);

            if (role == "guincheiro")
            {
                query = query.Where(a => a.UsuarioId == userId);
            }
            else if (role == "cliente")
            {
                query = query.Where(a => a.ClienteId == userId);
            }

            var atendimentos = await query.OrderByDescending(a => a.CriadoEm).ToListAsync();
            return Ok(atendimentos);
        }

        [HttpPost]
        public async Task<ActionResult<Atendimento>> CreateAtendimento([FromBody] Atendimento request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            uint.TryParse(userIdStr, out var loggedInUserId);

            var atendimento = new Atendimento
            {
                UsuarioId = loggedInUserId > 0 ? loggedInUserId : request.UsuarioId,
                ClienteId = request.ClienteId,
                NomeCliente = request.NomeCliente,
                TelefoneCliente = request.TelefoneCliente,
                DocCliente = request.DocCliente,
                EndRetirada = request.EndRetirada,
                EndDestino = request.EndDestino,
                Placa = request.Placa,
                TipoVeiculo = request.TipoVeiculo,
                Marca = request.Marca,
                Modelo = request.Modelo,
                Cor = request.Cor,
                DataAtendimento = request.DataAtendimento == default ? DateTime.UtcNow.Date : request.DataAtendimento,
                HoraAtendimento = request.HoraAtendimento == default ? DateTime.UtcNow.TimeOfDay : request.HoraAtendimento,
                Status = StatusAtendimento.em_coleta,
                CriadoEm = DateTime.UtcNow,
                AtualizadoEm = DateTime.UtcNow,
                VistoriaJson = request.VistoriaJson,
                HashRastreio = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper(),
                TokenCliente = Guid.NewGuid().ToString("N")
            };

            _context.Atendimentos.Add(atendimento);

            // Auto-cadastrar o veículo se tiver ClienteId e o cliente ainda não possuir esse veículo
            if (request.ClienteId.HasValue && !string.IsNullOrEmpty(request.Placa))
            {
                var veiculoExiste = await _context.Veiculos
                    .AnyAsync(v => v.UsuarioId == request.ClienteId.Value && v.Placa == request.Placa);
                
                if (!veiculoExiste)
                {
                    _context.Veiculos.Add(new GuinchoCheck.Api.Models.Veiculo
                    {
                        UsuarioId = request.ClienteId.Value,
                        Placa = request.Placa,
                        TipoVeiculo = request.TipoVeiculo,
                        Marca = request.Marca,
                        Modelo = request.Modelo,
                        Cor = request.Cor,
                        CriadoEm = DateTime.UtcNow,
                        Ativo = true
                    });
                }
            }

            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = atendimento.Id }, atendimento);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(uint id, [FromQuery] string? token)
        {
            var atendimento = await _context.Atendimentos
                .Include(a => a.Usuario)
                .Include(a => a.ChecklistItens)
                .Include(a => a.Danos)
                .Include(a => a.Fotos)
                .Include(a => a.StatusLogs)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (atendimento == null) return NotFound();

            if (!User.Identity!.IsAuthenticated && atendimento.TokenCliente != token)
            {
                return Unauthorized();
            }

            return Ok(atendimento);
        }

        public class UpdateStatusRequest { public string Status { get; set; } = string.Empty; }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(uint id, [FromBody] UpdateStatusRequest request)
        {
            var atendimento = await _context.Atendimentos.FindAsync(id);
            if (atendimento == null) return NotFound();

            var userIdStr = User.FindFirstValue("uid");
            uint.TryParse(userIdStr, out var userId);

            var oldStatus = atendimento.Status.ToString();
            
            if (Enum.TryParse<StatusAtendimento>(request.Status, true, out var parsedStatus))
            {
                atendimento.Status = parsedStatus;
                atendimento.AtualizadoEm = DateTime.UtcNow;

                if (parsedStatus == StatusAtendimento.entregue)
                {
                    atendimento.EntregueEm = DateTime.UtcNow;
                }

                _context.StatusLogs.Add(new StatusLog
                {
                    AtendimentoId = id,
                    UsuarioId = userId,
                    StatusAnterior = oldStatus,
                    StatusNovo = request.Status,
                    CriadoEm = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return Ok(atendimento);
            }

            return BadRequest("Status inválido");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Delete(uint id)
        {
            var atendimento = await _context.Atendimentos.FindAsync(id);
            if (atendimento == null) return NotFound();

            _context.Atendimentos.Remove(atendimento);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
