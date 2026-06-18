using GuinchoCheck.Api.Data;
using GuinchoCheck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GuinchoCheck.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardData()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            uint.TryParse(userIdStr, out var userId);
            
            var hoje = DateTime.Today;

            IQueryable<Atendimento> baseQuery = _context.Atendimentos;

            if (role == "cliente")
            {
                baseQuery = baseQuery.Where(a => a.ClienteId == userId);
            }
            else if (role == "guincheiro")
            {
                baseQuery = baseQuery.Where(a => a.UsuarioId == userId);
            }

            var totalAtendimentosHoje = await baseQuery
                .Where(a => a.CriadoEm >= hoje)
                .CountAsync();

            var totalAtendimentos = await baseQuery.CountAsync();

            var atendimentosPorTipo = await baseQuery
                .GroupBy(a => a.TipoVeiculo)
                .Select(g => new { Tipo = g.Key, Quantidade = g.Count() })
                .ToListAsync();

            var veiculosPorTipo = atendimentosPorTipo
                .Select(g => new { Tipo = g.Tipo.ToString(), Quantidade = g.Quantidade })
                .ToList();

            var motoristasAtivos = 0;
            if (role == "admin" || role == "operador")
            {
                motoristasAtivos = await _context.Usuarios
                    .Where(u => u.Ativo)
                    .CountAsync();
            }
            else if (role == "cliente")
            {
                motoristasAtivos = await _context.Veiculos
                    .Where(v => v.UsuarioId == userId)
                    .CountAsync();
            }

            var ultimosAtendimentos = await baseQuery
                .OrderByDescending(a => a.CriadoEm)
                .Take(5)
                .Select(a => new
                {
                    a.Id,
                    a.Placa,
                    a.TipoVeiculo,
                    a.Status,
                    a.CriadoEm
                })
                .ToListAsync();

            return Ok(new
            {
                totalAtendimentosHoje,
                totalAtendimentos,
                motoristasAtivos, // Reused as "Total de Veículos" for clients
                veiculosPorTipo,
                ultimosAtendimentos,
                role
            });
        }
    }
}
