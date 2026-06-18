using GuinchoCheck.Api.Data;
using GuinchoCheck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;

namespace GuinchoCheck.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Perfil)
                .Select(u => new
                {
                    u.Id,
                    u.Nome,
                    u.Email,
                    u.Telefone,
                    PerfilId = u.PerfilId,
                    Perfil = u.Perfil != null ? u.Perfil.Nome : "",
                    u.Ativo,
                    u.CriadoEm,
                    u.UltimoLogin
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // GET: api/usuarios/clientes
        [HttpGet("clientes")]
        public async Task<ActionResult<IEnumerable<object>>> GetClientes([FromQuery] string? q)
        {
            var query = _context.Usuarios.Where(u => u.PerfilId == 3 && u.Ativo);

            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(u => u.Nome.Contains(q) || (u.Telefone != null && u.Telefone.Contains(q)));
            }

            var clientes = await query
                .Select(u => new
                {
                    u.Id,
                    u.Nome,
                    u.Telefone,
                    u.Email
                })
                .Take(20)
                .ToListAsync();

            return Ok(clientes);
        }

        // POST: api/usuarios

        [HttpPost]
        public async Task<ActionResult<Usuario>> CreateUsuario([FromBody] RegistroRequest request)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { Message = "E-mail já cadastrado." });
            }

            var novoUsuario = new Usuario
            {
                Nome = request.Nome,
                Email = request.Email,
                SenhaHash = HashPassword(request.Senha),
                PerfilId = request.PerfilId > 0 ? request.PerfilId : 2, // Default to Guincheiro
                Ativo = request.Ativo ?? true,
                CriadoEm = DateTime.UtcNow
            };

            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsuarios), new { id = novoUsuario.Id }, new { novoUsuario.Id, novoUsuario.Nome, novoUsuario.Email });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUsuario(uint id, [FromBody] RegistroRequest request)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            if (!string.IsNullOrEmpty(request.Email) && request.Email != usuario.Email)
            {
                if (await _context.Usuarios.AnyAsync(u => u.Email == request.Email))
                    return BadRequest(new { Message = "E-mail já cadastrado." });
                usuario.Email = request.Email;
            }

            if (!string.IsNullOrEmpty(request.Nome)) usuario.Nome = request.Nome;
            if (!string.IsNullOrEmpty(request.Senha)) usuario.SenhaHash = HashPassword(request.Senha);
            if (request.PerfilId > 0) usuario.PerfilId = request.PerfilId;
            if (request.Ativo.HasValue) usuario.Ativo = request.Ativo.Value;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(uint id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("{id}/veiculos")]
        public async Task<IActionResult> GetVeiculosCliente(uint id)
        {
            var veiculos = await _context.Veiculos
                .Where(v => v.UsuarioId == id && v.Ativo)
                .OrderByDescending(v => v.CriadoEm)
                .ToListAsync();

            return Ok(veiculos);
        }

        [HttpPost("{id}/veiculos")]
        public async Task<IActionResult> AddVeiculoCliente(uint id, [FromBody] GuinchoCheck.Api.Models.Veiculo veiculo)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound("Cliente não encontrado");

            veiculo.UsuarioId = id;
            veiculo.CriadoEm = DateTime.UtcNow;
            veiculo.Ativo = true;

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

            return Ok(veiculo);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var u = await _context.Usuarios.Include(x => x.Perfil).FirstOrDefaultAsync(x => x.Email == email);
            if (u == null) return NotFound();

            return Ok(new
            {
                u.Id,
                u.Nome,
                u.Email,
                u.Telefone,
                u.Endereco,
                u.FotoPerfil,
                Perfil = u.Perfil?.Nome ?? ""
            });
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe([FromBody] UpdateMeRequest req)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var u = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email);
            if (u == null) return NotFound();

            if (!string.IsNullOrEmpty(req.Email) && req.Email != u.Email)
            {
                if (await _context.Usuarios.AnyAsync(x => x.Email == req.Email))
                    return BadRequest(new { Message = "E-mail já está em uso por outra conta." });
                u.Email = req.Email;
            }

            if (!string.IsNullOrEmpty(req.Nome)) u.Nome = req.Nome;
            if (!string.IsNullOrEmpty(req.Senha)) u.SenhaHash = HashPassword(req.Senha);
            if (req.Telefone != null) u.Telefone = req.Telefone;
            if (req.Endereco != null) u.Endereco = req.Endereco;
            // Foto is handled separately via upload now, but leaving this for backward compatibility if needed
            if (req.FotoPerfil != null) u.FotoPerfil = req.FotoPerfil;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("me/foto")]
        public async Task<IActionResult> UploadFoto(IFormFile file)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var u = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email);
            if (u == null) return NotFound();

            if (file == null || file.Length == 0)
                return BadRequest("Arquivo não selecionado.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "perfil");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            var fileUrl = $"/uploads/perfil/{uniqueFileName}";
            u.FotoPerfil = fileUrl;
            await _context.SaveChangesAsync();

            return Ok(new { url = fileUrl });
        }

        [HttpGet("test")]
        [AllowAnonymous]
        public async Task<IActionResult> TestLogin([FromQuery] string email, [FromQuery] string senha)
        {
            var u = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email);
            if (u == null) return Ok("Nao achou email");
            bool valid = BCrypt.Net.BCrypt.Verify(senha, u.SenhaHash);
            return Ok(new { email = u.Email, hash = u.SenhaHash, isValid = valid });
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }

    public class RegistroRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public uint PerfilId { get; set; }
        public bool? Ativo { get; set; }
    }

    public class UpdateMeRequest
    {
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Senha { get; set; }
        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
        public string? FotoPerfil { get; set; }
    }
}
