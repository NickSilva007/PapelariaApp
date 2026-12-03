using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Representa um usuário do sistema (tabela usuarios). A senha nunca fica no objeto.</summary>
public class Usuario
{
    [DisplayName("Código")]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Login { get; set; } = string.Empty;

    public string Perfil { get; set; } = string.Empty;

    public bool Ativo { get; set; }
}
