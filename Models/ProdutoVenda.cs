using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Produto exibido na lista de escolha da tela de venda (com estoque e promoção).</summary>
public class ProdutoVenda
{
    [Browsable(false)]
    public int ProdutoId { get; set; }

    public string Produto { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    [DisplayName("Preço")]
    public decimal PrecoVenda { get; set; }

    public int Estoque { get; set; }

    [DisplayName("Promoção (%)")]
    public decimal DescontoPct { get; set; }
}
