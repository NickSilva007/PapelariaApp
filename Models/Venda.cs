namespace PapelariaApp.Models;

/// <summary>Representa uma venda (tabela vendas) com os seus itens.</summary>
public class Venda
{
    public int Id { get; set; }
    public int? ClienteId { get; set; }   // null = consumidor final
    public int UsuarioId { get; set; }
    public string FormaPagamento { get; set; } = "DINHEIRO";
    public decimal ValorTotal { get; set; }
    public List<ItemVenda> Itens { get; set; } = new();
}
