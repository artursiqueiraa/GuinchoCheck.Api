using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GuinchoCheck.Api.Models
{
    [Table("atendimentos")]
    public class Atendimento
    {
        [Key]
        [Column("id")]
        public uint Id { get; set; }

        [Required]
        [Column("usuario_id")]
        public uint UsuarioId { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public Usuario? Usuario { get; set; }

        [StringLength(64)]
        [Column("token_cliente")]
        public string? TokenCliente { get; set; }

        [Column("status")]
        public StatusAtendimento Status { get; set; } = StatusAtendimento.em_coleta;

        [Required]
        [MaxLength(120)]
        [Column("nome_cliente")]
        public string NomeCliente { get; set; } = string.Empty;

        [MaxLength(20)]
        [Column("telefone_cliente")]
        public string? TelefoneCliente { get; set; }

        [MaxLength(30)]
        [Column("doc_cliente")]
        public string? DocCliente { get; set; }

        [MaxLength(255)]
        [Column("end_retirada")]
        public string? EndRetirada { get; set; }

        [MaxLength(100)]
        [Column("bairro_retirada")]
        public string? BairroRetirada { get; set; }

        [MaxLength(100)]
        [Column("cidade_retirada")]
        public string? CidadeRetirada { get; set; }

        [MaxLength(255)]
        [Column("end_destino")]
        public string? EndDestino { get; set; }

        [MaxLength(100)]
        [Column("bairro_destino")]
        public string? BairroDestino { get; set; }

        [MaxLength(100)]
        [Column("cidade_destino")]
        public string? CidadeDestino { get; set; }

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

        [Column("km_atual")]
        public uint? KmAtual { get; set; }

        [Column("estado_pneus")]
        public EstadoPneus? EstadoPneus { get; set; } = Models.EstadoPneus.bons;

        [Column("obs_danos")]
        public string? ObsDanos { get; set; }

        [Column("obs_gerais")]
        public string? ObsGerais { get; set; }

        [MaxLength(255)]
        [Column("assinatura_path")]
        public string? AssinaturaPath { get; set; }

        [MaxLength(255)]
        [Column("diagrama_path")]
        public string? DiagramaPath { get; set; }

        [Column("data_atendimento")]
        public DateTime DataAtendimento { get; set; }

        [Column("hora_atendimento")]
        public TimeSpan HoraAtendimento { get; set; }

        [Column("entregue_em")]
        public DateTime? EntregueEm { get; set; }

        [Column("nota_avaliacao")]
        public byte? NotaAvaliacao { get; set; }

        [Column("comentario_avaliacao")]
        public string? ComentarioAvaliacao { get; set; }

        [Column("guincho_lat", TypeName = "decimal(10, 8)")]
        public decimal? GuinchoLat { get; set; }

        [Column("guincho_lng", TypeName = "decimal(11, 8)")]
        public decimal? GuinchoLng { get; set; }

        [Column("criado_em")]
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        [Column("atualizado_em")]
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

        [Column("vistoria_json", TypeName = "longtext")]
        public string? VistoriaJson { get; set; }

        // Navigation properties
        public ICollection<ChecklistItem> ChecklistItens { get; set; } = new List<ChecklistItem>();
        public ICollection<Dano> Danos { get; set; } = new List<Dano>();
        public ICollection<Foto> Fotos { get; set; } = new List<Foto>();
        public ICollection<StatusLog> StatusLogs { get; set; } = new List<StatusLog>();

        [Column("cliente_id")]
        public uint? ClienteId { get; set; }

        [ForeignKey(nameof(ClienteId))]
        public Usuario? Cliente { get; set; }

        [Column("hash_rastreio")]
        public string? HashRastreio { get; set; }

        [Column("lat_atual")]
        public double? LatAtual { get; set; }

        [Column("lng_atual")]
        public double? LngAtual { get; set; }
    }
}
