using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("logs_erros")]
    public class LogErro
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [Column("mensagem")]
        public string Mensagem { get; set; } = string.Empty;

        [Column("stack_trace")]
        public string? StackTrace { get; set; }

        [Column("caminho_url")]
        public string? CaminhoUrl { get; set; }

        [Column("possivel_solucao")]
        public string? PossivelSolucao { get; set; }

        [Column("data_hora")]
        public DateTime DataHora { get; set; } = DateTime.UtcNow;
    }
}
