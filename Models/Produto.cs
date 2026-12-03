using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Representa um produto (tabela produtos) com os dados de estoque.</summary>
public class Produto
{
    [DisplayName("Código")]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    [Browsable(false)]
    public string Descricao { get; set; } = string.Empty;

    [DisplayName("Cód. barras")]
    public string CodigoBarras { get; set; } = string.Empty;

    [Browsable(false)]
    public int CategoriaId { get; set; }

    [DisplayName("Categoria")]
    public string CategoriaNome { get; set; } = string.Empty;

    [DisplayName("Preço custo")]
    public decimal PrecoCusto { get; set; }

    [DisplayName("Preço venda")]
    public decimal PrecoVenda { get; set; }

    public bool Ativo { get; set; } = true;

    [DisplayName("Estoque")]
    public int QuantidadeAtual { get; set; }

    [DisplayName("Mínimo")]
    public int QuantidadeMinima { get; set; }

    // Usada somente ao cadastrar um produto novo (entrada do estoque inicial)
    [Browsable(false)]
    public int QuantidadeInicial { get; set; }

    public override string ToString() => Nome;
}
