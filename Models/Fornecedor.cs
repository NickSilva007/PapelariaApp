using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Representa um fornecedor (tabela fornecedores).</summary>
public class Fornecedor
{
    [DisplayName("Código")]
    public int Id { get; set; }

    [DisplayName("Razão social")]
    public string RazaoSocial { get; set; } = string.Empty;

    [DisplayName("CNPJ")]
    public string Cnpj { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    [DisplayName("E-mail")]
    public string Email { get; set; } = string.Empty;

    [Browsable(false)]
    public string Endereco { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public override string ToString() => RazaoSocial;
}
