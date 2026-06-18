namespace GuinchoCheck.Api.Models
{
    public enum PerfilUsuario { admin, guincheiro }
    public enum StatusAtendimento { em_coleta, em_transporte, entregue, cancelado }
    public enum TipoVeiculo { moto, carro, pickup, caminhao }
    public enum EstadoPneus { bons, careca, furado }
    public enum TipoDano { amassado, riscado, quebrado }
    public enum VeiculoView { moto, carroFrente, carroTras, carroLateralEsq, carroLateralDir, carroTeto }
}
