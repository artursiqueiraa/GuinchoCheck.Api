using GuinchoCheck.Api.Data;
using GuinchoCheck.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuinchoCheck.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UploadsController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly AppDbContext _context;

        public UploadsController(IWebHostEnvironment environment, AppDbContext context)
        {
            _environment = environment;
            _context = context;
        }

        [HttpPost("fotos")]
        public async Task<IActionResult> UploadFoto([FromForm] IFormFile file, [FromForm] uint atendimentoId, [FromForm] string slotLabel)
        {
            if (file == null || file.Length == 0) return BadRequest("Nenhum arquivo enviado.");

            var uploadsFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "fotos");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{atendimentoId}_{slotLabel}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var arquivoPath = $"/uploads/fotos/{fileName}";

            var foto = new Foto
            {
                AtendimentoId = atendimentoId,
                SlotLabel = slotLabel,
                ArquivoPath = arquivoPath,
                TamanhoBytes = (uint)file.Length,
                CriadoEm = DateTime.UtcNow
            };
            
            _context.Fotos.Add(foto);
            await _context.SaveChangesAsync();
            
            return Ok(new { arquivoPath, tamanhoBytes = file.Length });
        }

        [HttpPost("assinatura")]
        public async Task<IActionResult> UploadAssinatura([FromForm] IFormFile file, [FromForm] uint atendimentoId)
        {
            if (file == null || file.Length == 0) return BadRequest("Nenhum arquivo enviado.");

            var uploadsFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "assinaturas");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var fileName = $"ass_{atendimentoId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var arquivoPath = $"/uploads/assinaturas/{fileName}";
            
            var atendimento = await _context.Atendimentos.FindAsync(atendimentoId);
            if (atendimento != null)
            {
                atendimento.AssinaturaPath = arquivoPath;
                await _context.SaveChangesAsync();
            }

            return Ok(new { arquivoPath });
        }
    }
}
