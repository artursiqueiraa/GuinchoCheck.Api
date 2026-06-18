using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace GuinchoCheck.Api.Models
{
    [Table("perfis_acesso")]
    public class PerfilAcesso
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("permissoes_json")]
        public string PermissoesJson { get; set; } = "[]";

        [NotMapped]
        public List<string> Permissoes
        {
            get => string.IsNullOrEmpty(PermissoesJson) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(PermissoesJson) ?? new List<string>();
            set => PermissoesJson = JsonSerializer.Serialize(value);
        }

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
