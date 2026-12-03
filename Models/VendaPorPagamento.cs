using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Total vendido por forma de pagamento.</summary>
public class VendaPorPagamento
{
    [DisplayName("Forma de pagamento")]
    public string FormaPagamento { get; set; } = string.Empty;

    [DisplayName("Vendas")]
    public int Quantidade { get; set; }

    public decimal Total { get; set; }
}
