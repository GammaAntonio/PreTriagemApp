namespace PreTriagemApp.Models.Entities;

public class UnidadeSaude
{
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Especialidade { get; set; } = string.Empty;
    public string? Telefone { get; set; }
}