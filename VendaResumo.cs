using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Linha do histórico de vendas (vem da view vw_historico_vendas).</summary>
public class VendaResumo
{
    [DisplayName("Venda")]
    public int Id { get; set; }

    public DateTime Data { get; set; }

    public string Cliente { get; set; } = string.Empty;

    public string Vendedor { get; set; } = string.Empty;

    [DisplayName("Pagamento")]
    public string FormaPagamento { get; set; } = string.Empty;

    [DisplayName("Total")]
    public decimal ValorTotal { get; set; }

    [DisplayName("Situação")]
    public string Status { get; set; } = string.Empty;
}
