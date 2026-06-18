using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("status_log")]
    public class StatusLog
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [Column("atendimento_id")]
        public uint AtendimentoId { get; set; }

        [ForeignKey(nameof(AtendimentoId))]
        public Atendimento Atendimento { get; set; } = null!;

        [Required]
        [Column("usuario_id")]
        public uint UsuarioId { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public Usuario Usuario { get; set; } = null!;

        [MaxLength(30)]
        [Column("status_anterior")]
        public string? StatusAnterior { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("status_novo")]
        public string StatusNovo { get; set; } = string.Empty;

        [Column("observacao")]
        public string? Observacao { get; set; }

        [Column("criado_em")]
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
