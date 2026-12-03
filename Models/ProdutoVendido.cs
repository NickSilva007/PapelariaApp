using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Produto no ranking dos mais vendidos.</summary>
public class ProdutoVendido
{
    public string Produto { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    [DisplayName("Qtd. vendida")]
    public int QuantidadeVendida { get; set; }

    [DisplayName("Total vendido")]
    public decimal TotalVendido { get; set; }
}
