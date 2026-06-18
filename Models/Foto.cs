using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("fotos")]
    public class Foto
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [Column("atendimento_id")]
        public uint AtendimentoId { get; set; }

        [ForeignKey(nameof(AtendimentoId))]
        public Atendimento? Atendimento { get; set; }

        [Required]
        [MaxLength(60)]
        [Column("slot_label")]
        public string SlotLabel { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("arquivo_path")]
        public string ArquivoPath { get; set; } = string.Empty;

        [Column("tamanho_bytes")]
        public uint? TamanhoBytes { get; set; }

        [Column("criado_em")]
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
