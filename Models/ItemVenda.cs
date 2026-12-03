using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Item de uma venda (tabela itens_venda). Também é a linha do carrinho na tela de venda.</summary>
public class ItemVenda
{
    [Browsable(false)]
    public int ProdutoId { get; set; }

    public string Produto { get; set; } = string.Empty;

    [DisplayName("Qtd.")]
    public int Quantidade { get; set; }

    [DisplayName("Preço unit.")]
    public decimal PrecoUnitario { get; set; }

    // Percentual da promoção ativa do produto (0 = sem promoção)
    [Browsable(false)]
    public decimal PercentualPromocao { get; set; }

    [DisplayName("Desconto")]
    public decimal Desconto { get; set; }

    public decimal Subtotal => Math.Round(PrecoUnitario * Quantidade - Desconto, 2);

    /// <summary>Recalcula o desconto da promoção conforme a quantidade atual.</summary>
    public void RecalcularDesconto() =>
        Desconto = Math.Round(PrecoUnitario * Quantidade * PercentualPromocao / 100m, 2);

    public void AdicionarQuantidade(int quantidade)
    {
        Quantidade += quantidade;
        RecalcularDesconto();
    }
}
