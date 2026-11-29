namespace TecPrint.Web.Models;

public class OrdemViewModel
{
    public int Id { get; set; }
    public string NumeroOS { get; set; } = string.Empty;
    public int ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public int? EquipamentoId { get; set; }
    public string? EquipamentoDescricao { get; set; }
    public int UsuarioAberturaId { get; set; }
    public string UsuarioAberturaNome { get; set; } = string.Empty;
    public int? UsuarioResponsavelId { get; set; }
    public string? UsuarioResponsavelNome { get; set; }
    public string DescricaoProblema { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DataAbertura { get; set; }
    public DateTime? DataPrevisao { get; set; }
    public DateTime? DataConclusao { get; set; }
    public decimal? ValorOrcamento { get; set; }
    public decimal? ValorFinal { get; set; }
    public string? Observacoes { get; set; }
}

public class ClienteViewModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string? Documento { get; set; }
}