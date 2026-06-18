using GuinchoCheck.Api.Data;
using GuinchoCheck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GuinchoCheck.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VeiculosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VeiculosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVeiculo(uint id, [FromBody] Veiculo updatedVeiculo)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null) return NotFound("Veículo não encontrado");

            // Verifica se o usuário autenticado é o dono do veículo ou um admin
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var u = await _context.Usuarios.Include(x => x.Perfil).FirstOrDefaultAsync(x => x.Email == email);
            if (u == null) return Unauthorized();

            if (veiculo.UsuarioId != u.Id && u.Perfil?.Nome != "Administrador")
            {
                return Forbid("Você não tem permissão para editar este veículo.");
            }

            veiculo.Placa = updatedVeiculo.Placa.ToUpper().Trim();
            veiculo.TipoVeiculo = updatedVeiculo.TipoVeiculo;
            veiculo.Marca = updatedVeiculo.Marca;
            veiculo.Modelo = updatedVeiculo.Modelo;
            veiculo.Cor = updatedVeiculo.Cor;

            await _context.SaveChangesAsync();
            return Ok(veiculo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVeiculo(uint id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null) return NotFound("Veículo não encontrado");

            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var u = await _context.Usuarios.Include(x => x.Perfil).FirstOrDefaultAsync(x => x.Email == email);
            if (u == null) return Unauthorized();

            if (veiculo.UsuarioId != u.Id && u.Perfil?.Nome != "Administrador")
            {
                return Forbid("Você não tem permissão para excluir este veículo.");
            }

            // Exclusão lógica para manter histórico de atendimentos
            veiculo.Ativo = false;
            await _context.SaveChangesAsync();
            
            return Ok();
        }
    }
}
