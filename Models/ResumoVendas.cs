namespace PapelariaApp.Models;

/// <summary>Indicadores do relatório de vendas em um período.</summary>
public class ResumoVendas
{
    public int QuantidadeVendas { get; set; }
    public decimal ValorTotal { get; set; }

    public decimal TicketMedio => QuantidadeVendas > 0 ? ValorTotal / QuantidadeVendas : 0;
}
