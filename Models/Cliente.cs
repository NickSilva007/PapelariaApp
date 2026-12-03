using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Representa um cliente (tabela clientes).</summary>
public class Cliente
{
    [DisplayName("Código")]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    [DisplayName("CPF")]
    public string Cpf { get; set; } = string.Empty;

    public string Telefone { get; set; } = string.Empty;

    [DisplayName("E-mail")]
    public string Email { get; set; } = string.Empty;

    [Browsable(false)]
    public string Endereco { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public override string ToString() => Nome;
}
