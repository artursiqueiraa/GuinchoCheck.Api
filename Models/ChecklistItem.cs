using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("checklist_itens")]
    public class ChecklistItem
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
        [MaxLength(50)]
        [Column("item_key")]
        public string ItemKey { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("item_label")]
        public string ItemLabel { get; set; } = string.Empty;

        [Column("presente")]
        public bool Presente { get; set; } = false;
    }
}
