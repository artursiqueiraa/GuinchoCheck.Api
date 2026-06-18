using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("logs_auditoria")]
    public class LogAuditoria
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("tabela_alterada")]
        public string TabelaAlterada { get; set; } = string.Empty;

        [Column("registro_id")]
        public string RegistroId { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("acao")]
        public string Acao { get; set; } = string.Empty; // Insercao, Atualizacao, Exclusao

        [Column("usuario_id")]
        public uint? UsuarioId { get; set; }

        [Column("valores_antigos")]
        public string? ValoresAntigos { get; set; } // JSON

        [Column("valores_novos")]
        public string? ValoresNovos { get; set; } // JSON

        [Column("data_hora")]
        public DateTime DataHora { get; set; } = DateTime.UtcNow;
    }
}
