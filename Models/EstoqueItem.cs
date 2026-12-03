using System.ComponentModel;

namespace PapelariaApp.Models;

/// <summary>Linha da consulta de estoque (produto + saldo atual).</summary>
public class EstoqueItem
{
    [Browsable(false)]
    public int ProdutoId { get; set; }

    public string Produto { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    [DisplayName("Qtd. atual")]
    public int QuantidadeAtual { get; set; }

    [DisplayName("Qtd. mínima")]
    public int QuantidadeMinima { get; set; }

    [DisplayName("Situação")]
    public string Situacao => QuantidadeAtual <= QuantidadeMinima ? "BAIXO" : "OK";
}
