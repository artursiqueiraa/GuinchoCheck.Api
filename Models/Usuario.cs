using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [MaxLength(120)]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(180)]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("senha_hash")]
        public string SenhaHash { get; set; } = string.Empty;

        [Column("perfil_id")]
        public uint PerfilId { get; set; }

        [ForeignKey(nameof(PerfilId))]
        public PerfilAcesso? Perfil { get; set; }

        [MaxLength(20)]
        [Column("telefone")]
        public string? Telefone { get; set; }

        [MaxLength(255)]
        [Column("endereco")]
        public string? Endereco { get; set; }

        [MaxLength(255)]
        [Column("foto_perfil")]
        public string? FotoPerfil { get; set; }

        [Column("ativo")]
        public bool Ativo { get; set; } = true;

        [Column("criado_em")]
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        [Column("ultimo_login")]
        public DateTime? UltimoLogin { get; set; }

        [InverseProperty("Usuario")]
        public ICollection<Atendimento> Atendimentos { get; set; } = new List<Atendimento>();

        [InverseProperty("Usuario")]
        public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
    }
}
