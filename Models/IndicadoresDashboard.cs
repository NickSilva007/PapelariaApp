namespace PapelariaApp.Models;

public class IndicadoresDashboard
{
    public int VendasHoje { get; set; }
    public decimal FaturamentoHoje { get; set; }
    public decimal FaturamentoMes { get; set; }
    public int ProdutosEstoqueBaixo { get; set; }
    public int ClientesAtivos { get; set; }
}
