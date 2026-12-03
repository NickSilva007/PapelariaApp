using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Registro do histórico de entradas e saídas (tabela movimentacoes_estoque).</summary>
public class Movimentacao
{
    [Browsable(false)]
    public int Id { get; set; }

    public DateTime Data { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public int Quantidade { get; set; }

    public string Motivo { get; set; } = string.Empty;

    [DisplayName("Usuário")]
    public string Usuario { get; set; } = string.Empty;
}
