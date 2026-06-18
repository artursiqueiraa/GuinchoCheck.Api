using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("danos")]
    public class Dano
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [Column("atendimento_id")]
        public uint AtendimentoId { get; set; }

        [ForeignKey(nameof(AtendimentoId))]
        public Atendimento? Atendimento { get; set; }

        [Column("tipo")]
        public TipoDano Tipo { get; set; }

        [Column("pos_x", TypeName = "decimal(6, 2)")]
        public decimal PosX { get; set; }

        [Column("pos_y", TypeName = "decimal(6, 2)")]
        public decimal PosY { get; set; }

        [Column("veiculo_view")]
        public VeiculoView VeiculoView { get; set; } = VeiculoView.moto;
    }
}
