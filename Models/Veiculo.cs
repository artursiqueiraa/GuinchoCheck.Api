using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("veiculos")]
    public class Veiculo
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [Column("usuario_id")]
        public uint UsuarioId { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public Usuario? Usuario { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("placa")]
        public string Placa { get; set; } = string.Empty;

        [Column("tipo_veiculo")]
        public TipoVeiculo TipoVeiculo { get; set; } = TipoVeiculo.moto;

        [MaxLength(60)]
        [Column("marca")]
        public string? Marca { get; set; }

        [MaxLength(60)]
        [Column("modelo")]
        public string? Modelo { get; set; }

        [MaxLength(40)]
        [Column("cor")]
        public string? Cor { get; set; }

        [Column("ano")]
        public ushort? Ano { get; set; }

        [Column("ativo")]
        public bool Ativo { get; set; } = true;

        [Column("criado_em")]
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
